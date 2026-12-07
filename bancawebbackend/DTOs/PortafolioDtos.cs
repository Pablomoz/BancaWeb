using System.ComponentModel.DataAnnotations;

namespace BancaWeb.Api.DTOs;

public sealed class PortafolioItemDto
{
    public int PortafolioId { get; set; }
    public int InstrumentoId { get; set; }
    public string Simbolo { get; set; } = string.Empty;
    public string NombreInstrumento { get; set; } = string.Empty;
    public string TipoInstrumento { get; set; } = string.Empty;
    public string Mercado { get; set; } = string.Empty;
    public string Moneda { get; set; } = string.Empty;
    public string? Administradora { get; set; }
    public string? Serie { get; set; }
    public decimal? TacAnual { get; set; }
    public string? Sector { get; set; }
    public DateTime FechaCompra { get; set; }
    public decimal Cantidad { get; set; }
    public decimal PrecioCompra { get; set; }
    public string MonedaCompra { get; set; } = "CLP";
    public decimal MontoInvertido { get; set; }
    public decimal PrecioActual { get; set; }
    public DateTime? FechaPrecioActual { get; set; }
    public decimal ValorActualMonedaOrigen { get; set; }
    public decimal MontoInvertidoClp { get; set; }
    public decimal ValorActualClp { get; set; }
    public decimal GananciaPerdidaClp { get; set; }
    public decimal RentabilidadNominalPct { get; set; }
    public decimal RentabilidadRealVsUfPct { get; set; }
    public decimal PesoPortafolioPct { get; set; }
    public decimal? TasaPactada { get; set; }
    public int? PlazoDias { get; set; }
    public DateTime? FechaVencimiento { get; set; }
    public string? Notas { get; set; }
}

public sealed class ResumenPortafolioDto
{
    public decimal TotalInvertidoClp { get; set; }
    public decimal ValorActualTotalClp { get; set; }
    public decimal GananciaPerdidaTotalClp { get; set; }
    public decimal RentabilidadNominalTotalPct { get; set; }
    public decimal RentabilidadRealVsUfPct { get; set; }
    public decimal VariacionUfReferenciaPct { get; set; }
    public int CantidadPosiciones { get; set; }
    public List<DistribucionTipoDto> DistribucionPorTipo { get; set; } = [];
    public List<PortafolioItemDto> Posiciones { get; set; } = [];
}

public sealed class DistribucionTipoDto
{
    public string TipoInstrumento { get; set; } = string.Empty;
    public string Etiqueta { get; set; } = string.Empty;
    public decimal ValorActualClp { get; set; }
    public decimal Porcentaje { get; set; }
}

public sealed class RegistrarInversionRequest
{
    [Required]
    [Range(1, int.MaxValue)]
    public int InstrumentoId { get; set; }

    [Required]
    public DateTime FechaCompra { get; set; }

    [Required]
    [Range(0.000001, double.MaxValue)]
    public decimal Cantidad { get; set; }

    [Required]
    [Range(0.000001, double.MaxValue)]
    public decimal PrecioCompra { get; set; }

    [Required]
    [RegularExpression("^(CLP|USD|UF)$", ErrorMessage = "La moneda debe ser CLP, USD o UF.")]
    public string MonedaCompra { get; set; } = "CLP";

    [Range(0, 100)]
    public decimal? TasaPactada { get; set; }

    [Range(1, 3650)]
    public int? PlazoDias { get; set; }

    [MaxLength(300)]
    public string? Notas { get; set; }
}

public sealed class RegistrarInversionResponse
{
    public int PortafolioId { get; set; }
    public int InstrumentoId { get; set; }
    public string Simbolo { get; set; } = string.Empty;
    public string NombreInstrumento { get; set; } = string.Empty;
    public string TipoInstrumento { get; set; } = string.Empty;
    public string Mercado { get; set; } = string.Empty;
    public string Moneda { get; set; } = string.Empty;
    public DateTime FechaCompra { get; set; }
    public decimal Cantidad { get; set; }
    public decimal PrecioCompra { get; set; }
    public string MonedaCompra { get; set; } = string.Empty;
    public decimal MontoInvertido { get; set; }
    public decimal? TasaPactada { get; set; }
    public int? PlazoDias { get; set; }
    public DateTime? FechaVencimiento { get; set; }
    public string? Notas { get; set; }
    public DateTime FechaRegistro { get; set; }
}
