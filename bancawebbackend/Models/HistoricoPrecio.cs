namespace BancaWeb.Api.Models;

/// <summary>
/// Entidad que mapea exactamente la tabla dbo.HistoricoPrecios de SQL Server.
/// </summary>
public sealed class HistoricoPrecio
{
    public long HistoricoId { get; set; }
    public int InstrumentoId { get; set; }
    public string? Simbolo { get; set; }
    public DateTime Fecha { get; set; }
    public decimal PrecioApertura { get; set; }
    public decimal PrecioMaximo { get; set; }
    public decimal PrecioMinimo { get; set; }
    public decimal PrecioCierre { get; set; }
    public long Volumen { get; set; }
    public string Fuente { get; set; } = string.Empty;
    public DateTime FechaRegistro { get; set; }
}
