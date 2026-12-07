using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;
using BancaWeb.Api.DTOs;
using BancaWeb.Api.Interfaces;

namespace BancaWeb.Api.Services;

/// <summary>
/// Integración REAL en vivo con fuentes oficiales vía IHttpClientFactory:
/// - mindicador.cl (UF actual + UF hace 1 año para variación real, TPM, Dólar Observado, IPC)
/// - Yahoo Finance / Finnhub (histórico OHLC real 90 días para acciones EE. UU. y Bolsa de Santiago)
/// - CMF Chile oficial (cmfchile.cl — valores cuota reales diarios por RUN y Serie de Fondos Mutuos)
/// </summary>
public sealed partial class ExternalMarketService(
    IHttpClientFactory httpClientFactory,
    IIndicadorRepository indicadorRepository,
    IInversionRepository inversionRepository,
    IAnalisisFinancieroService analisisService,
    IConfiguration configuration,
    ILogger<ExternalMarketService> logger) : IExternalMarketService
{
    private static readonly CultureInfo EsCl = CultureInfo.GetCultureInfo("es-CL");

    private static readonly Dictionary<string, (string Run, string Serie)> CmfFondosMap = new(StringComparer.OrdinalIgnoreCase)
    {
        ["FM-BE-9765-9-WEB"] = ("9765", "WEB"),
        ["FM-BE-9765-9"]     = ("9765", "CLASICO"),
        ["FM-BE-9766-7-WEB"] = ("9766", "WEB"),
        ["FM-BE-9766-7"]     = ("9766", "CLASICO"),
        ["FM-BE-9768-3-WEB"] = ("9768", "WEB"),
        ["FM-BE-9768-3"]     = ("9768", "CLASICO"),
        ["FM-BESTADO-CONV"]  = ("8320", "WEB"),
        ["FM-BESTADO-AHCP"]  = ("9291", "A"),
        ["FM-BESTADO-RFUT"]  = ("9074", "A"),
        ["FM-BESTADO-ACC-CL"]= ("8536", "CLASI"),
        ["FM-BESTADO-PERFC"] = ("8845", "CLASI"),
        ["FM-FINTUAL-RISKY"] = ("9570", "A")
    };

    [GeneratedRegex(@"ventana\('(?<url>/institucional/inc/valores_cuota/valor_serie\.php[^']+)'\)", RegexOptions.IgnoreCase)]
    private static partial Regex CmfDownloadUrlRegex();

    [GeneratedRegex(@"<tr[^>]*>\s*<td[^>]*>\s*(?<fecha>\d{2}/\d{2}/\d{4})\s*</td>\s*<td[^>]*>[^<]*</td>\s*<td[^>]*>[^<]*</td>\s*<td[^>]*>[^<]*</td>\s*<td[^>]*>\s*(?<cuota>[\d\.,]+)\s*</td>", RegexOptions.IgnoreCase | RegexOptions.Singleline)]
    private static partial Regex CmfNavRowRegex();

    public async Task<ResumenIndicadoresDto> SincronizarIndicadoresMindicadorAsync(CancellationToken cancellationToken = default)
    {
        var client = httpClientFactory.CreateClient("MindicadorClient");

        try
        {
            // 1. Indicadores del día (UF, TPM, Dólar, IPC)
            using var response = await client.GetAsync(string.Empty, cancellationToken);
            response.EnsureSuccessStatusCode();

            await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
            using var doc = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);
            var root = doc.RootElement;

            await GuardarSiExisteAsync(root, "uf", "UF", "Unidad de Fomento (UF)", "CLP");
            await GuardarSiExisteAsync(root, "tpm", "TPM", "Tasa de Política Monetaria", "%");
            await GuardarSiExisteAsync(root, "dolar", "DOLAR", "Dólar Observado", "CLP");
            await GuardarSiExisteAsync(root, "ipc", "IPC", "Índice de Precios al Consumidor", "%");

            // 2. UF real hace 1 año exacto para variación anual UF real (sin estimación)
            var haceUnAnio = DateTime.Today.AddYears(-1);
            var fechaStr = haceUnAnio.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture);
            try
            {
                using var ufResp = await client.GetAsync($"uf/{fechaStr}", cancellationToken);
                if (ufResp.IsSuccessStatusCode)
                {
                    await using var ufStream = await ufResp.Content.ReadAsStreamAsync(cancellationToken);
                    using var ufDoc = await JsonDocument.ParseAsync(ufStream, cancellationToken: cancellationToken);
                    if (ufDoc.RootElement.TryGetProperty("serie", out var serie) && serie.GetArrayLength() > 0)
                    {
                        var item = serie[0];
                        var valorHaceAnio = item.GetProperty("valor").GetDecimal();
                        var fechaHaceAnio = DateTime.Parse(item.GetProperty("fecha").GetString()!, CultureInfo.InvariantCulture).Date;
                        await indicadorRepository.GuardarIndicadorEconomicoAsync(
                            "UF", "Unidad de Fomento (UF)", "CLP", fechaHaceAnio, valorHaceAnio, 0m, "mindicador.cl");
                    }
                }
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "No se pudo consultar UF de hace 1 año ({Fecha}).", fechaStr);
            }

            // 3. Serie reciente del dólar para variación diaria real
            try
            {
                using var dolResp = await client.GetAsync("dolar", cancellationToken);
                if (dolResp.IsSuccessStatusCode)
                {
                    await using var dolStream = await dolResp.Content.ReadAsStreamAsync(cancellationToken);
                    using var dolDoc = await JsonDocument.ParseAsync(dolStream, cancellationToken: cancellationToken);
                    if (dolDoc.RootElement.TryGetProperty("serie", out var serie) && serie.GetArrayLength() >= 2)
                    {
                        var hoy = serie[0];
                        var ayer = serie[1];
                        var valHoy = hoy.GetProperty("valor").GetDecimal();
                        var valAyer = ayer.GetProperty("valor").GetDecimal();
                        var fHoy = DateTime.Parse(hoy.GetProperty("fecha").GetString()!, CultureInfo.InvariantCulture).Date;
                        var fAyer = DateTime.Parse(ayer.GetProperty("fecha").GetString()!, CultureInfo.InvariantCulture).Date;
                        var varDiaria = valAyer > 0 ? Math.Round(((valHoy - valAyer) / valAyer) * 100m, 4) : 0m;

                        await indicadorRepository.GuardarIndicadorEconomicoAsync(
                            "DOLAR", "Dólar Observado", "CLP", fAyer, valAyer, 0m, "mindicador.cl");
                        await indicadorRepository.GuardarIndicadorEconomicoAsync(
                            "DOLAR", "Dólar Observado", "CLP", fHoy, valHoy, varDiaria, "mindicador.cl");
                    }
                }
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "No se pudo consultar serie reciente del dólar en mindicador.cl.");
            }

            logger.LogInformation("Indicadores económicos reales sincronizados desde mindicador.cl.");
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Error al sincronizar mindicador.cl.");
        }

        return await analisisService.ObtenerResumenIndicadoresAsync();
    }

    public async Task<int> SincronizarAccionesFinnhubAsync(CancellationToken cancellationToken = default)
    {
        var acciones = (await inversionRepository.ObtenerInstrumentosAsync("ACCION")).ToList();
        var yahooClient = httpClientFactory.CreateClient("YahooFinanceClient");
        var actualizadas = 0;

        foreach (var accion in acciones)
        {
            try
            {
                var yahooSymbol = accion.Mercado.Equals("CL", StringComparison.OrdinalIgnoreCase)
                    ? $"{accion.Simbolo}.SN"
                    : accion.Simbolo;

                var url = $"v8/finance/chart/{Uri.EscapeDataString(yahooSymbol)}?range=3mo&interval=1d";
                using var response = await yahooClient.GetAsync(url, cancellationToken);
                if (!response.IsSuccessStatusCode) continue;

                await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
                using var doc = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);

                if (!doc.RootElement.TryGetProperty("chart", out var chart) ||
                    !chart.TryGetProperty("result", out var results) ||
                    results.ValueKind != JsonValueKind.Array ||
                    results.GetArrayLength() == 0)
                {
                    continue;
                }

                var result = results[0];
                if (!result.TryGetProperty("timestamp", out var timestamps) ||
                    !result.TryGetProperty("indicators", out var indicators) ||
                    !indicators.TryGetProperty("quote", out var quotes) ||
                    quotes.GetArrayLength() == 0)
                {
                    continue;
                }

                var quote = quotes[0];
                var opens = quote.GetProperty("open");
                var highs = quote.GetProperty("high");
                var lows = quote.GetProperty("low");
                var closes = quote.GetProperty("close");
                var volumes = quote.GetProperty("volume");

                var count = timestamps.GetArrayLength();
                var guardadosAccion = 0;

                for (var i = 0; i < count; i++)
                {
                    if (closes[i].ValueKind != JsonValueKind.Number) continue;
                    var close = closes[i].GetDecimal();
                    if (close <= 0m) continue;

                    var open = opens[i].ValueKind == JsonValueKind.Number && opens[i].GetDecimal() > 0 ? opens[i].GetDecimal() : close;
                    var high = highs[i].ValueKind == JsonValueKind.Number && highs[i].GetDecimal() > 0 ? highs[i].GetDecimal() : close;
                    var low = lows[i].ValueKind == JsonValueKind.Number && lows[i].GetDecimal() > 0 ? lows[i].GetDecimal() : close;
                    var vol = volumes[i].ValueKind == JsonValueKind.Number ? volumes[i].GetInt64() : 0L;
                    var fecha = DateTimeOffset.FromUnixTimeSeconds(timestamps[i].GetInt64()).UtcDateTime.Date;

                    await inversionRepository.GuardarHistoricoPrecioAsync(new GuardarHistoricoPrecioRequest
                    {
                        InstrumentoId = accion.InstrumentoId,
                        Simbolo = accion.Simbolo,
                        Fecha = fecha,
                        PrecioApertura = open,
                        PrecioMaximo = high,
                        PrecioMinimo = low,
                        PrecioCierre = close,
                        Volumen = vol,
                        Fuente = "YahooFinance"
                    });
                    guardadosAccion++;
                }

                if (guardadosAccion > 0)
                {
                    actualizadas++;
                    logger.LogInformation("Acción {Simbolo} ({Yahoo}) sincronizada con {Dias} días reales.", accion.Simbolo, yahooSymbol, guardadosAccion);
                }
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Error al sincronizar histórico real para acción {Simbolo}.", accion.Simbolo);
            }
        }

        // Si adicionalmente hay API Key de Finnhub configurada, actualizar quote intradía de US
        var apiKey = configuration["ExternalApis:Finnhub:ApiKey"];
        if (!string.IsNullOrWhiteSpace(apiKey) && !apiKey.StartsWith("REPLACE_", StringComparison.OrdinalIgnoreCase))
        {
            var finnhubClient = httpClientFactory.CreateClient("FinnhubClient");
            foreach (var accion in acciones.Where(a => a.Mercado.Equals("US", StringComparison.OrdinalIgnoreCase)))
            {
                try
                {
                    var url = $"quote?symbol={Uri.EscapeDataString(accion.Simbolo)}&token={Uri.EscapeDataString(apiKey)}";
                    using var response = await finnhubClient.GetAsync(url, cancellationToken);
                    if (!response.IsSuccessStatusCode) continue;

                    await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
                    using var doc = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);
                    var current = doc.RootElement.TryGetProperty("c", out var cProp) ? cProp.GetDecimal() : 0m;
                    if (current <= 0m) continue;

                    await inversionRepository.GuardarHistoricoPrecioAsync(new GuardarHistoricoPrecioRequest
                    {
                        InstrumentoId = accion.InstrumentoId,
                        Simbolo = accion.Simbolo,
                        Fecha = DateTime.Today,
                        PrecioApertura = current,
                        PrecioMaximo = current,
                        PrecioMinimo = current,
                        PrecioCierre = current,
                        Volumen = 0,
                        Fuente = "Finnhub"
                    });
                }
                catch (Exception ex)
                {
                    logger.LogWarning(ex, "Error quote Finnhub para {Simbolo}.", accion.Simbolo);
                }
            }
        }

        return actualizadas;
    }

    public async Task<int> SincronizarFondosMutuosCmfAsync(CancellationToken cancellationToken = default)
    {
        var client = httpClientFactory.CreateClient("BuscaFondosCmfClient");
        var fondos = (await inversionRepository.ObtenerInstrumentosAsync("FONDO_MUTUO", "CL")).ToList();
        var hoy = DateTime.Today;
        var inicio = hoy.AddDays(-90);
        var actualizados = 0;

        foreach (var fondo in fondos)
        {
            if (!CmfFondosMap.TryGetValue(fondo.Simbolo, out var cmfInfo))
            {
                continue;
            }

            try
            {
                var endpoint = $"institucional/mercados/entidad.php?mercado=V&rut={cmfInfo.Run}&grupo=&tipoentidad=RGFMU&vig=VI&control=svs&pestania=7";
                var formFields = new Dictionary<string, string>
                {
                    ["mercado"] = "V",
                    ["rut"] = cmfInfo.Run,
                    ["grupo"] = "",
                    ["tipoentidad"] = "RGFMU",
                    ["vig"] = "VI",
                    ["control"] = "svs",
                    ["pestania"] = "7",
                    ["ddi"] = inicio.Day.ToString("00", CultureInfo.InvariantCulture),
                    ["mmi"] = inicio.Month.ToString("00", CultureInfo.InvariantCulture),
                    ["aai"] = inicio.Year.ToString("0000", CultureInfo.InvariantCulture),
                    ["ddf"] = hoy.Day.ToString("00", CultureInfo.InvariantCulture),
                    ["mmf"] = hoy.Month.ToString("00", CultureInfo.InvariantCulture),
                    ["aaf"] = hoy.Year.ToString("0000", CultureInfo.InvariantCulture),
                    ["se"] = cmfInfo.Serie,
                    ["sub_consulta_fi"] = "Consultar"
                };

                using var postResponse = await client.PostAsync(endpoint, new FormUrlEncodedContent(formFields), cancellationToken);
                if (!postResponse.IsSuccessStatusCode) continue;

                var postHtml = await postResponse.Content.ReadAsStringAsync(cancellationToken);
                var matchUrl = CmfDownloadUrlRegex().Match(postHtml);
                if (!matchUrl.Success)
                {
                    logger.LogWarning("CMF no devolvió link de valores cuota para {Simbolo} (RUN {Run} Serie {Serie}).",
                        fondo.Simbolo, cmfInfo.Run, cmfInfo.Serie);
                    continue;
                }

                var detailRelativeUrl = matchUrl.Groups["url"].Value.TrimStart('/');
                using var detailResponse = await client.GetAsync(detailRelativeUrl, cancellationToken);
                if (!detailResponse.IsSuccessStatusCode) continue;

                var tableHtml = await detailResponse.Content.ReadAsStringAsync(cancellationToken);
                var rows = CmfNavRowRegex().Matches(tableHtml);
                var guardados = 0;

                foreach (Match row in rows)
                {
                    var fechaTxt = row.Groups["fecha"].Value.Trim();
                    var cuotaTxt = row.Groups["cuota"].Value.Trim();

                    if (!DateTime.TryParseExact(fechaTxt, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var fecha))
                        continue;

                    if (!decimal.TryParse(cuotaTxt, NumberStyles.Number, EsCl, out var valorCuota) || valorCuota <= 0m)
                        continue;

                    await inversionRepository.GuardarHistoricoPrecioAsync(new GuardarHistoricoPrecioRequest
                    {
                        InstrumentoId = fondo.InstrumentoId,
                        Simbolo = fondo.Simbolo,
                        Fecha = fecha,
                        PrecioApertura = valorCuota,
                        PrecioMaximo = valorCuota,
                        PrecioMinimo = valorCuota,
                        PrecioCierre = valorCuota,
                        Volumen = 0,
                        Fuente = "CMF Chile"
                    });
                    guardados++;
                }

                if (guardados > 0)
                {
                    actualizados++;
                    logger.LogInformation("CMF Chile: {Simbolo} (RUN {Run} Serie {Serie}) sincronizado con {Dias} valores cuota reales.",
                        fondo.Simbolo, cmfInfo.Run, cmfInfo.Serie, guardados);
                }
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Error consultando CMF Chile para {Simbolo} (RUN {Run}).", fondo.Simbolo, cmfInfo.Run);
            }
        }

        return actualizados;
    }

    public async Task<SincronizacionMercadoResultadoDto> SincronizarMercadoCompletoAsync(CancellationToken cancellationToken = default)
    {
        var resultado = new SincronizacionMercadoResultadoDto();

        var indicadores = await SincronizarIndicadoresMindicadorAsync(cancellationToken);
        resultado.MindicadorSincronizado = indicadores.Uf is not null;
        resultado.IndicadoresActualizados = new[] { indicadores.Uf, indicadores.Tpm, indicadores.Dolar, indicadores.Ipc }
            .Count(x => x is not null);
        resultado.Mensajes.Add($"mindicador.cl: UF ${indicadores.Uf?.Valor:N2} (Var. anual real {indicadores.VariacionUfAnualEstimada:N2}%), TPM {indicadores.Tpm?.Valor:N2}%, Dólar ${indicadores.Dolar?.Valor:N2}.");

        resultado.AccionesActualizadas = await SincronizarAccionesFinnhubAsync(cancellationToken);
        resultado.Mensajes.Add($"Bolsa CL & EE. UU. (Yahoo Finance): {resultado.AccionesActualizadas} acciones actualizadas con histórico real de 90 días.");

        resultado.FondosMutuosActualizados = await SincronizarFondosMutuosCmfAsync(cancellationToken);
        resultado.Mensajes.Add($"CMF Chile oficial (cmfchile.cl): {resultado.FondosMutuosActualizados} fondos mutuos sincronizados con valor cuota real.");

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
