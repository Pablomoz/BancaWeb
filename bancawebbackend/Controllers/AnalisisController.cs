using BancaWeb.Api.DTOs;
using BancaWeb.Api.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BancaWeb.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public sealed class AnalisisController(IAnalisisFinancieroService analisisService) : ControllerBase
{
    [HttpGet("depositos-vs-uf")]
    [ProducesResponseType(typeof(ApiResponse<List<DepositoPlazoComparativaDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<List<DepositoPlazoComparativaDto>>>> ObtenerDepositosVsUf()
    {
        var datos = await analisisService.ObtenerDepositosComparativaUfAsync();
        return Ok(ApiResponse<List<DepositoPlazoComparativaDto>>.Ok(datos, "Comparativa de Depósitos a Plazo vs UF calculada."));
    }

    [HttpGet("cuentas-ahorro")]
    [ProducesResponseType(typeof(ApiResponse<List<DepositoPlazoComparativaDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<List<DepositoPlazoComparativaDto>>>> ObtenerCuentasAhorroVsUf()
    {
        var datos = await analisisService.ObtenerCuentasAhorroComparativaUfAsync();
        return Ok(ApiResponse<List<DepositoPlazoComparativaDto>>.Ok(datos, "Comparativa de Cuentas de Ahorro vs UF calculada."));
    }

    [HttpPost("depositos-vs-uf/simular")]
    [ProducesResponseType(typeof(ApiResponse<SimularDepositoResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<SimularDepositoResponse>>> SimularDeposito(
        [FromBody] SimularDepositoRequest request)
    {
        var simulacion = await analisisService.SimularDepositoPlazoVsUfAsync(request);
        return Ok(ApiResponse<SimularDepositoResponse>.Ok(simulacion, "Simulación de Depósito a Plazo vs UF ejecutada."));
    }

    [HttpGet("fondos-mutuos")]
    [ProducesResponseType(typeof(ApiResponse<List<FondoMutuoRankingDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<List<FondoMutuoRankingDto>>>> ObtenerRankingFondosMutuos()
    {
        var ranking = await analisisService.ObtenerRankingFondosMutuosAsync();
        return Ok(ApiResponse<List<FondoMutuoRankingDto>>.Ok(ranking, "Ranking de Fondos Mutuos calculado."));
    }

    [HttpGet("radar-acciones")]
    [ProducesResponseType(typeof(ApiResponse<List<RadarAccionDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<List<RadarAccionDto>>>> ObtenerRadarAcciones()
    {
        var radar = await analisisService.ObtenerRadarAccionesAsync();
        return Ok(ApiResponse<List<RadarAccionDto>>.Ok(radar, "Radar técnico de Acciones (SMA 20/50 y RSI 14) calculado."));
    }

    [HttpGet("ranking-global")]
    [ProducesResponseType(typeof(ApiResponse<List<RankingGlobalInstrumentoDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<List<RankingGlobalInstrumentoDto>>>> ObtenerRankingGlobal()
    {
        var ranking = await analisisService.ObtenerRankingGlobalInstrumentosAsync();
        return Ok(ApiResponse<List<RankingGlobalInstrumentoDto>>.Ok(ranking, "Ranking global de instrumentos generado."));
    }
}
