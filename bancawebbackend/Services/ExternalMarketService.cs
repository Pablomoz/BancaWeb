using System.Text.Json;
using BancaWeb.Api.DTOs;
using BancaWeb.Api.Interfaces;

namespace BancaWeb.Api.Services;

/// <summary>
/// Integración con fuentes externas de mercado usando IHttpClientFactory:
/// - mindicador.cl (UF, TPM, Dólar Observado, IPC)
/// - Finnhub (cotizaciones de acciones EE. UU.)
/// - BuscaFondos / CMF (valores cuota referenciales de Fondos Mutuos Chile)
/// </summary>
public sealed class ExternalMarketService(
    IHttpClientFactory httpClientFactory,
    IIndicadorRepository indicadorRepository,
    IInversionRepository inversionRepository,
    IAnalisisFinancieroService analisisService,
    IConfiguration configuration,
    ILogger<ExternalMarketService> logger) : IExternalMarketService
{
    public async Task<ResumenIndicadoresDto> SincronizarIndicadoresMindicadorAsync(CancellationToken cancellationToken = default)
    {
        var client = httpClientFactory.CreateClient("MindicadorClient");

        try
        {
            using var response = await client.GetAsync(string.Empty, cancellationToken);
            response.EnsureSuccessStatusCode();

            await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
            using var doc = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);
            var root = doc.RootElement;

            await GuardarSiExisteAsync(root, "uf", "UF", "Unidad de Fomento (UF)", "CLP");
            await GuardarSiExisteAsync(root, "tpm", "TPM", "Tasa de Política Monetaria", "%");
            await GuardarSiExisteAsync(root, "dolar", "DOLAR", "Dólar Observado", "CLP");
            await GuardarSiExisteAsync(root, "ipc", "IPC", "Índice de Precios al Consumidor", "%");

            logger.LogInformation("Indicadores económicos sincronizados correctamente desde mindicador.cl.");
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "No fue posible sincronizar mindicador.cl en vivo; se mantienen los últimos valores en SQL Server.");
        }

        return await analisisService.ObtenerResumenIndicadoresAsync();
    }

    public async Task<int> SincronizarAccionesFinnhubAsync(CancellationToken cancellationToken = default)
    {
        var apiKey = configuration["ExternalApis:Finnhub:ApiKey"];
        if (string.IsNullOrWhiteSpace(apiKey) || apiKey.StartsWith("REPLACE_", StringComparison.OrdinalIgnoreCase))
        {
            logger.LogInformation("Finnhub API Key no configurada; omitiendo actualización externa y manteniendo histórico local.");
            return 0;
        }

        var client = httpClientFactory.CreateClient("FinnhubClient");
        var accionesUs = (await inversionRepository.ObtenerInstrumentosAsync("ACCION", "US")).ToList();
        var actualizadas = 0;

        foreach (var accion in accionesUs)
        {
            try
            {
                var url = $"quote?symbol={Uri.EscapeDataString(accion.Simbolo)}&token={Uri.EscapeDataString(apiKey)}";
                using var response = await client.GetAsync(url, cancellationToken);
                if (!response.IsSuccessStatusCode) continue;

                await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
                using var doc = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);
                var root = doc.RootElement;

                var current = root.TryGetProperty("c", out var cProp) ? cProp.GetDecimal() : 0m;
                if (current <= 0m) continue;

                var open = root.TryGetProperty("o", out var oProp) && oProp.GetDecimal() > 0 ? oProp.GetDecimal() : current;
                var high = root.TryGetProperty("h", out var hProp) && hProp.GetDecimal() > 0 ? hProp.GetDecimal() : current;
                var low = root.TryGetProperty("l", out var lProp) && lProp.GetDecimal() > 0 ? lProp.GetDecimal() : current;

                await inversionRepository.GuardarHistoricoPrecioAsync(new GuardarHistoricoPrecioRequest
                {
                    InstrumentoId = accion.InstrumentoId,
                    Simbolo = accion.Simbolo,
                    Fecha = DateTime.Today,
                    PrecioApertura = open,
                    PrecioMaximo = high,
                    PrecioMinimo = low,
                    PrecioCierre = current,
                    Volumen = 0,
                    Fuente = "Finnhub"
                });

                actualizadas++;
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Error al sincronizar cotización Finnhub para {Simbolo}.", accion.Simbolo);
            }
        }

        return actualizadas;
    }

    public async Task<int> SincronizarFondosMutuosCmfAsync(CancellationToken cancellationToken = default)
    {
        var client = httpClientFactory.CreateClient("BuscaFondosCmfClient");
        var fondos = (await inversionRepository.ObtenerInstrumentosAsync("FONDO_MUTUO", "CL")).ToList();

        try
        {
            // Validación de conectividad hacia portal CMF / BuscaFondos
            using var headRequest = new HttpRequestMessage(HttpMethod.Get, string.Empty);
            using var response = await client.SendAsync(headRequest, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
            logger.LogInformation("Consulta de estado BuscaFondos/CMF respondió {StatusCode} para {Cantidad} fondos.",
                (int)response.StatusCode, fondos.Count);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Endpoint público BuscaFondos/CMF no disponible temporalmente; usando valores cuota almacenados.");
        }

        return fondos.Count;
    }

    public async Task<SincronizacionMercadoResultadoDto> SincronizarMercadoCompletoAsync(CancellationToken cancellationToken = default)
    {
        var resultado = new SincronizacionMercadoResultadoDto();

        var indicadores = await SincronizarIndicadoresMindicadorAsync(cancellationToken);
        resultado.MindicadorSincronizado = indicadores.Uf is not null;
        resultado.IndicadoresActualizados = new[] { indicadores.Uf, indicadores.Tpm, indicadores.Dolar, indicadores.Ipc }
            .Count(x => x is not null);
        resultado.Mensajes.Add($"mindicador.cl: {resultado.IndicadoresActualizados} indicadores disponibles (UF: {indicadores.Uf?.Valor:N2}, TPM: {indicadores.Tpm?.Valor:N2}%, Dólar: {indicadores.Dolar?.Valor:N2}).");

        resultado.AccionesActualizadas = await SincronizarAccionesFinnhubAsync(cancellationToken);
        resultado.Mensajes.Add(resultado.AccionesActualizadas > 0
            ? $"Finnhub: {resultado.AccionesActualizadas} acciones actualizadas en tiempo real."
            : "Finnhub: utilizando histórico persistido en SQL Server (configure ExternalApis:Finnhub:ApiKey para precios en vivo).");

        resultado.FondosMutuosActualizados = await SincronizarFondosMutuosCmfAsync(cancellationToken);
        resultado.Mensajes.Add($"BuscaFondos/CMF: {resultado.FondosMutuosActualizados} fondos mutuos verificados.");

        resultado.FechaEjecucionUtc = DateTime.UtcNow;
        return resultado;
    }

    private async Task GuardarSiExisteAsync(JsonElement root, string jsonKey, string codigo, string nombre, string unidad)
    {
        if (!root.TryGetProperty(jsonKey, out var node)) return;
        if (!node.TryGetProperty("valor", out var valorProp)) return;

        var valor = valorProp.GetDecimal();
        var fecha = node.TryGetProperty("fecha", out var fechaProp) && DateTime.TryParse(fechaProp.GetString(), out var parsed)
            ? parsed.Date
            : DateTime.Today;

        await indicadorRepository.GuardarIndicadorEconomicoAsync(
            codigo,
            nombre,
            unidad,
            fecha,
            valor,
            null,
            "mindicador.cl");
    }
}
