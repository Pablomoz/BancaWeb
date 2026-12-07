using System.ComponentModel.DataAnnotations;

namespace BancaWeb.Api.DTOs;

public sealed class GuardarHistoricoPrecioRequest
{
    public int? InstrumentoId { get; set; }

    [MaxLength(30)]
    public string? Simbolo { get; set; }

    [Required]
    public DateTime Fecha { get; set; }

    [Range(0.000001, double.MaxValue)]
    public decimal PrecioApertura { get; set; }

    [Range(0.000001, double.MaxValue)]
    public decimal PrecioMaximo { get; set; }

    [Range(0.000001, double.MaxValue)]
    public decimal PrecioMinimo { get; set; }

    [Required]
    [Range(0.000001, double.MaxValue)]
    public decimal PrecioCierre { get; set; }

    public long Volumen { get; set; }

    [MaxLength(60)]
    public string Fuente { get; set; } = "MANUAL";
}

public sealed class SincronizacionMercadoResultadoDto
{
    public bool MindicadorSincronizado { get; set; }
    public int IndicadoresActualizados { get; set; }
    public int AccionesActualizadas { get; set; }
    public int FondosMutuosActualizados { get; set; }
    public List<string> Mensajes { get; set; } = [];
    public DateTime FechaEjecucionUtc { get; set; } = DateTime.UtcNow;
}
