namespace BancaWeb.Api.Models;

/// <summary>
/// Entidad que mapea exactamente la tabla dbo.Instrumentos de SQL Server.
/// </summary>
public sealed class Instrumento
{
    public int InstrumentoId { get; set; }
    public string Simbolo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string TipoInstrumento { get; set; } = string.Empty; // ACCION | FONDO_MUTUO | DEPOSITO_PLAZO
    public string Mercado { get; set; } = string.Empty;         // CL | US
    public string Moneda { get; set; } = string.Empty;          // CLP | USD | UF
    public string? Administradora { get; set; }
    public string? Serie { get; set; }
    public decimal? TacAnual { get; set; }
    public decimal? TasaNominalAnual { get; set; }
    public int? PlazoDias { get; set; }
    public string? Sector { get; set; }
    public bool Activo { get; set; }
    public DateTime FechaCreacion { get; set; }
}
