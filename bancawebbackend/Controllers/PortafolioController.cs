using BancaWeb.Api.DTOs;
using BancaWeb.Api.Interfaces;
using BancaWeb.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace BancaWeb.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public sealed class PortafolioController(IInversionService inversionService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<ResumenPortafolioDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<ResumenPortafolioDto>>> ObtenerPortafolio(
        [FromQuery] string? tipoInstrumento = null,
        [FromQuery] string? mercado = null)
    {
        var resumen = await inversionService.ObtenerResumenPortafolioAsync(tipoInstrumento, mercado);
        return Ok(ApiResponse<ResumenPortafolioDto>.Ok(resumen, "Portafolio obtenido correctamente."));
    }

    [HttpGet("instrumentos")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<Instrumento>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IEnumerable<Instrumento>>>> ObtenerInstrumentos(
        [FromQuery] string? tipoInstrumento = null,
        [FromQuery] string? mercado = null)
    {
        var instrumentos = await inversionService.ObtenerInstrumentosAsync(tipoInstrumento, mercado);
        return Ok(ApiResponse<IEnumerable<Instrumento>>.Ok(instrumentos, "Catálogo de instrumentos obtenido correctamente."));
    }

    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<RegistrarInversionResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<RegistrarInversionResponse>>> RegistrarInversion(
        [FromBody] RegistrarInversionRequest request)
    {
        var creada = await inversionService.RegistrarInversionAsync(request);
        return CreatedAtAction(
            nameof(ObtenerPortafolio),
            new { id = creada.PortafolioId },
            ApiResponse<RegistrarInversionResponse>.Ok(creada, "Inversión registrada exitosamente en el portafolio."));
    }

    [HttpDelete("{portafolioId:int}")]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<bool>>> EliminarInversion(int portafolioId)
    {
        var eliminada = await inversionService.EliminarInversionAsync(portafolioId);
        if (!eliminada)
        {
            return NotFound(ApiResponse<object>.Error($"No se encontró la inversión con ID {portafolioId}."));
        }

        return Ok(ApiResponse<bool>.Ok(true, "Inversión eliminada del portafolio."));
    }
}
