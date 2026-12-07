namespace BancaWeb.Api.DTOs;

public sealed class IndicadorEconomicoDto
{
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string UnidadMedida { get; set; } = string.Empty;
    public DateTime Fecha { get; set; }
    public decimal Valor { get; set; }
    public decimal VariacionDiaria { get; set; }
    public string Fuente { get; set; } = string.Empty;
}

public sealed class ResumenIndicadoresDto
{
    public IndicadorEconomicoDto? Uf { get; set; }
    public IndicadorEconomicoDto? Tpm { get; set; }
    public IndicadorEconomicoDto? Dolar { get; set; }
    public IndicadorEconomicoDto? Ipc { get; set; }
    public decimal VariacionUfAnualEstimada { get; set; }
    public DateTime UltimaActualizacionUtc { get; set; }
}
