using BancaWeb.Api.DTOs;
using BancaWeb.Api.Models;

namespace BancaWeb.Api.Interfaces;

/// <summary>
/// Servicio de negocio para la gestión de portafolio, instrumentos e histórico de precios.
/// </summary>
public interface IInversionService
{
    Task<IEnumerable<Instrumento>> ObtenerInstrumentosAsync(string? tipoInstrumento = null, string? mercado = null);
    Task<ResumenPortafolioDto> ObtenerResumenPortafolioAsync(string? tipoInstrumento = null, string? mercado = null);
    Task<RegistrarInversionResponse> RegistrarInversionAsync(RegistrarInversionRequest request);
    Task<bool> EliminarInversionAsync(int portafolioId);
    Task<HistoricoPrecio> GuardarHistoricoPrecioAsync(GuardarHistoricoPrecioRequest request);
    Task<IEnumerable<HistoricoPrecio>> ObtenerHistoricoPreciosAsync(string simbolo, int dias = 120);
}
