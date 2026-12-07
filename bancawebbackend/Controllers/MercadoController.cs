using BancaWeb.Api.DTOs;
using BancaWeb.Api.Interfaces;
using BancaWeb.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace BancaWeb.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public sealed class MercadoController(
    IInversionService inversionService,
    IExternalMarketService externalMarketService) : ControllerBase
{
    [HttpGet("historico/{simbolo}")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<HistoricoPrecio>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IEnumerable<HistoricoPrecio>>>> ObtenerHistorico(
        string simbolo,
        [FromQuery] int dias = 90)
    {
        var historico = await inversionService.ObtenerHistoricoPreciosAsync(simbolo, dias);
        return Ok(ApiResponse<IEnumerable<HistoricoPrecio>>.Ok(historico, $"Histórico de precios para {simbolo}."));
    }

    [HttpPost("historico")]
    [ProducesResponseType(typeof(ApiResponse<HistoricoPrecio>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<HistoricoPrecio>>> GuardarHistoricoPrecio(
        [FromBody] GuardarHistoricoPrecioRequest request)
    {
        var guardado = await inversionService.GuardarHistoricoPrecioAsync(request);
        return Ok(ApiResponse<HistoricoPrecio>.Ok(guardado, "Registro de precio histórico guardado correctamente."));
    }

    [HttpPost("sincronizar")]
    [ProducesResponseType(typeof(ApiResponse<SincronizacionMercadoResultadoDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<SincronizacionMercadoResultadoDto>>> SincronizarMercado(
        CancellationToken cancellationToken)
    {
        var resultado = await externalMarketService.SincronizarMercadoCompletoAsync(cancellationToken);
        return Ok(ApiResponse<SincronizacionMercadoResultadoDto>.Ok(resultado, "Sincronización de mercado completada."));
    }
}
