namespace BancaWeb.Api.Models;

/// <summary>
/// Entidad que mapea exactamente la tabla dbo.Portafolio de SQL Server.
/// </summary>
public sealed class Portafolio
{
    public int PortafolioId { get; set; }
    public int InstrumentoId { get; set; }
    public DateTime FechaCompra { get; set; }
    public decimal Cantidad { get; set; }
    public decimal PrecioCompra { get; set; }
    public string MonedaCompra { get; set; } = "CLP";
    public decimal MontoInvertido { get; set; }
    public decimal? TasaPactada { get; set; }
    public int? PlazoDias { get; set; }
    public DateTime? FechaVencimiento { get; set; }
    public string? Notas { get; set; }
    public bool Activo { get; set; }
    public DateTime FechaRegistro { get; set; }
}
