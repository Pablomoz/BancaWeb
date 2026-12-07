using System.ComponentModel.DataAnnotations;

namespace BancaWeb.Api.DTOs;

public sealed class AnalisisComparativoDbRow
{
    public int InstrumentoId { get; set; }
    public string Simbolo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string TipoInstrumento { get; set; } = string.Empty;
    public string Mercado { get; set; } = string.Empty;
    public string Moneda { get; set; } = string.Empty;
    public string? Administradora { get; set; }
    public string? Serie { get; set; }
    public decimal? TacAnual { get; set; }
    public decimal? TasaNominalAnual { get; set; }
    public int? PlazoDias { get; set; }
    public string? Sector { get; set; }
    public decimal PrecioActual { get; set; }
    public DateTime? FechaUltimoPrecio { get; set; }
    public decimal? PrecioHace30Dias { get; set; }
    public decimal? PrecioHace60Dias { get; set; }
    public decimal Rentabilidad30Dias { get; set; }
    public decimal RentabilidadNominalAnualizada { get; set; }
    public decimal VariacionUfAnual { get; set; }
    public decimal TpmActual { get; set; }
    public decimal RentabilidadRealVsUf { get; set; }
}

public sealed class DepositoPlazoComparativaDto
{
    public int InstrumentoId { get; set; }
    public string Simbolo { get; set; } = string.Empty;
    public string TipoInstrumento { get; set; } = "DEPOSITO_PLAZO";
    public string Banco { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string? Serie { get; set; }
    public string Moneda { get; set; } = string.Empty;
    public int PlazoDias { get; set; }
    public decimal TasaNominalAnual { get; set; }
    public decimal TasaMensualEquivalente { get; set; }
    public decimal VariacionUfAnual { get; set; }
    public decimal TpmReferencia { get; set; }
    public decimal RentabilidadRealVsUf { get; set; }
    public decimal SpreadSobreTpm { get; set; }
    public bool SuperaInflacionUf { get; set; }
}

public sealed class SimularDepositoRequest
{
    [Required]
    [Range(1000, 10000000000)]
    public decimal MontoClp { get; set; }

    [Required]
    [Range(7, 1080)]
    public int PlazoDias { get; set; }

    [Required]
    [Range(0.01, 50)]
    public decimal TasaNominalAnualPct { get; set; }

    [Range(0, 30)]
    public decimal? VariacionUfAnualProyectadaPct { get; set; }
}

public sealed class SimularDepositoResponse
{
    public decimal MontoInicialClp { get; set; }
    public int PlazoDias { get; set; }
    public decimal TasaNominalAnualPct { get; set; }
    public decimal InteresGanadoNominalClp { get; set; }
    public decimal MontoFinalNominalClp { get; set; }
    public decimal VariacionUfAnualAplicadaPct { get; set; }
    public decimal PerdidaPoderAdquisitivoUfClp { get; set; }
    public decimal GananciaRealClp { get; set; }
    public decimal RentabilidadRealAnualizadaPct { get; set; }
    public bool ConvieneFrenteAUf { get; set; }
    public string Veredicto { get; set; } = string.Empty;
}

public sealed class FondoMutuoRankingDto
{
    public int Ranking { get; set; }
    public int InstrumentoId { get; set; }
    public string Simbolo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string Administradora { get; set; } = string.Empty;
    public string Serie { get; set; } = string.Empty;
    public string Moneda { get; set; } = string.Empty;
    public string Categoria { get; set; } = string.Empty;
    public decimal ValorCuotaActual { get; set; }
    public decimal TacAnualPct { get; set; }
    public decimal Rentabilidad30DiasPct { get; set; }
    public decimal RentabilidadPeriodoPct { get; set; }
    public decimal RentabilidadNetaTacPct { get; set; }
    public decimal RentabilidadRealVsUfPct { get; set; }
    public decimal ScoreEficiencia { get; set; }
}

public sealed class PuntoSerieTecnicaDto
{
    public DateTime Fecha { get; set; }
    public decimal PrecioCierre { get; set; }
    public decimal? Sma20 { get; set; }
    public decimal? Sma50 { get; set; }
}

public sealed class RadarAccionDto
{
    public int InstrumentoId { get; set; }
    public string Simbolo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string Mercado { get; set; } = string.Empty;
    public string Moneda { get; set; } = string.Empty;
    public string Sector { get; set; } = string.Empty;
    public decimal PrecioActual { get; set; }
    public decimal Variacion30DiasPct { get; set; }
    public decimal Sma20 { get; set; }
    public decimal Sma50 { get; set; }
    public decimal Rsi14 { get; set; }
    public string TendenciaCruce { get; set; } = string.Empty; // ALCISTA | BAJISTA | NEUTRAL
    public string SenalTecnica { get; set; } = string.Empty;   // COMPRA | MANTENER | VENTA
    public string Justificacion { get; set; } = string.Empty;
    public decimal RentabilidadRealVsUfPct { get; set; }
    public List<PuntoSerieTecnicaDto> SerieHistorica { get; set; } = [];
}

public sealed class RankingGlobalInstrumentoDto
{
    public int Posicion { get; set; }
    public string Simbolo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string TipoInstrumento { get; set; } = string.Empty;
    public string Mercado { get; set; } = string.Empty;
    public decimal RentabilidadNominalPct { get; set; }
    public decimal RentabilidadRealVsUfPct { get; set; }
    public decimal SpreadVsTpmPct { get; set; }
    public string Calificacion { get; set; } = string.Empty;
}

public sealed class DashboardConsolidadoDto
{
    public ResumenIndicadoresDto Indicadores { get; set; } = new();
    public ResumenPortafolioDto Portafolio { get; set; } = new();
    public List<DepositoPlazoComparativaDto> DepositosVsUf { get; set; } = [];
    public List<DepositoPlazoComparativaDto> CuentasAhorroVsUf { get; set; } = [];
    public List<FondoMutuoRankingDto> RankingFondosMutuos { get; set; } = [];
    public List<RadarAccionDto> RadarAcciones { get; set; } = [];
    public List<RankingGlobalInstrumentoDto> RankingGlobal { get; set; } = [];
    public DateTime GeneradoUtc { get; set; } = DateTime.UtcNow;
}
