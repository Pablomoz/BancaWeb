using BancaWeb.Api.DTOs;
using BancaWeb.Api.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BancaWeb.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public sealed class DashboardController(IAnalisisFinancieroService analisisService) : ControllerBase
{
    /// <summary>
    /// Retorna la vista consolidada del Dashboard: indicadores (UF, TPM, Dólar), portafolio,
    /// comparativa de Depósitos a Plazo vs UF, ranking de Fondos Mutuos y radar técnico de Acciones.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<DashboardConsolidadoDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<DashboardConsolidadoDto>>> ObtenerDashboard()
    {
        var dashboard = await analisisService.ObtenerDashboardConsolidadoAsync();
        return Ok(ApiResponse<DashboardConsolidadoDto>.Ok(dashboard, "Dashboard consolidado generado correctamente."));
    }
}
