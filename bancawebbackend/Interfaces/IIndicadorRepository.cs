using BancaWeb.Api.Models;

namespace BancaWeb.Api.Interfaces;

/// <summary>
/// Contrato de acceso a datos para indicadores económicos (UF, TPM, Dólar, IPC).
/// </summary>
public interface IIndicadorRepository
{
    Task<IEnumerable<IndicadorEconomico>> ObtenerIndicadoresRecientesAsync();
    Task<IndicadorEconomico> GuardarIndicadorEconomicoAsync(
        string codigo,
        string nombre,
        string unidadMedida,
        DateTime fecha,
        decimal valor,
        decimal? variacionDiaria = null,
        string fuente = "mindicador.cl");
}
