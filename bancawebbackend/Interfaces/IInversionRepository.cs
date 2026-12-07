using BancaWeb.Api.DTOs;
using BancaWeb.Api.Models;

namespace BancaWeb.Api.Interfaces;

/// <summary>
/// Contrato de acceso a datos para inversiones, instrumentos, histórico de precios y análisis comparativo.
/// Toda consulta se ejecuta exclusivamente vía Stored Procedures con Dapper.
/// </summary>
public interface IInversionRepository
{
    Task<IEnumerable<Instrumento>> ObtenerInstrumentosAsync(string? tipoInstrumento = null, string? mercado = null);
    Task<IEnumerable<PortafolioItemDto>> ObtenerPortafolioAsync(string? tipoInstrumento = null, string? mercado = null);
    Task<RegistrarInversionResponse> RegistrarInversionAsync(RegistrarInversionRequest request);
    Task<bool> EliminarInversionAsync(int portafolioId);
    Task<HistoricoPrecio> GuardarHistoricoPrecioAsync(GuardarHistoricoPrecioRequest request);
    Task<IEnumerable<HistoricoPrecio>> ObtenerHistoricoPreciosAsync(int? instrumentoId, string? simbolo, int dias = 120);
    Task<IEnumerable<AnalisisComparativoDbRow>> ObtenerAnalisisComparativoAsync(string? tipoInstrumento = null);
}
