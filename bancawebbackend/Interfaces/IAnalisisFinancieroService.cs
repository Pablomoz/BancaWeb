using BancaWeb.Api.DTOs;

namespace BancaWeb.Api.Interfaces;

/// <summary>
/// Motor de análisis cuantitativo y financiero: rentabilidad real vs UF, SMA 20/50, RSI 14 y rankings.
/// </summary>
public interface IAnalisisFinancieroService
{
    Task<DashboardConsolidadoDto> ObtenerDashboardConsolidadoAsync();
    Task<ResumenIndicadoresDto> ObtenerResumenIndicadoresAsync();
    Task<List<DepositoPlazoComparativaDto>> ObtenerDepositosComparativaUfAsync();
    Task<List<DepositoPlazoComparativaDto>> ObtenerCuentasAhorroComparativaUfAsync();
    Task<SimularDepositoResponse> SimularDepositoPlazoVsUfAsync(SimularDepositoRequest request);
    Task<List<FondoMutuoRankingDto>> ObtenerRankingFondosMutuosAsync();
    Task<List<RadarAccionDto>> ObtenerRadarAccionesAsync();
    Task<List<RankingGlobalInstrumentoDto>> ObtenerRankingGlobalInstrumentosAsync();
}
