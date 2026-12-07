namespace BancaWeb.Api.Models;

/// <summary>
/// Entidad que mapea exactamente la tabla dbo.IndicadoresEconomicos de SQL Server.
/// </summary>
public sealed class IndicadorEconomico
{
    public int IndicadorId { get; set; }
    public string Codigo { get; set; } = string.Empty; // UF | TPM | DOLAR | IPC
    public string Nombre { get; set; } = string.Empty;
    public string UnidadMedida { get; set; } = string.Empty;
    public DateTime Fecha { get; set; }
    public decimal Valor { get; set; }
    public decimal? VariacionDiaria { get; set; }
    public string Fuente { get; set; } = string.Empty;
    public DateTime FechaRegistro { get; set; }
}
