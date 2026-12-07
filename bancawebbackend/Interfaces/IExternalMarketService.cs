using BancaWeb.Api.DTOs;

namespace BancaWeb.Api.Interfaces;

/// <summary>
/// Servicio de integración con APIs externas (mindicador.cl, BuscaFondos/CMF y Finnhub) vía HttpClientFactory.
/// </summary>
public interface IExternalMarketService
{
    Task<ResumenIndicadoresDto> SincronizarIndicadoresMindicadorAsync(CancellationToken cancellationToken = default);
    Task<int> SincronizarAccionesFinnhubAsync(CancellationToken cancellationToken = default);
    Task<int> SincronizarFondosMutuosCmfAsync(CancellationToken cancellationToken = default);
    Task<SincronizacionMercadoResultadoDto> SincronizarMercadoCompletoAsync(CancellationToken cancellationToken = default);
}
