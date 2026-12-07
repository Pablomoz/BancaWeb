using BancaWeb.Api.DTOs;
using BancaWeb.Api.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BancaWeb.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public sealed class IndicadoresController(
    IAnalisisFinancieroService analisisService,
    IExternalMarketService externalMarketService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<ResumenIndicadoresDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<ResumenIndicadoresDto>>> ObtenerIndicadores()
    {
        var indicadores = await analisisService.ObtenerResumenIndicadoresAsync();
        return Ok(ApiResponse<ResumenIndicadoresDto>.Ok(indicadores, "Indicadores económicos obtenidos correctamente."));
    }

    [HttpPost("sincronizar")]
    [ProducesResponseType(typeof(ApiResponse<ResumenIndicadoresDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<ResumenIndicadoresDto>>> SincronizarMindicador(CancellationToken cancellationToken)
    {
        var indicadores = await externalMarketService.SincronizarIndicadoresMindicadorAsync(cancellationToken);
        return Ok(ApiResponse<ResumenIndicadoresDto>.Ok(indicadores, "Indicadores económicos actualizados desde mindicador.cl."));
    }
}
