using BancaWeb.Api.DTOs;
using BancaWeb.Api.Interfaces;
using BancaWeb.Api.Models;

namespace BancaWeb.Api.Services;

/// <summary>
/// Motor de análisis cuantitativo y financiero de BancaWeb:
/// - Rentabilidad real vs. UF (ecuación de Fisher)
/// - Medias móviles simples SMA 20 y SMA 50
/// - Índice de Fuerza Relativa (RSI 14)
/// - Generación de señales técnicas (COMPRA / MANTENER / VENTA) y rankings
/// </summary>
public sealed class AnalisisFinancieroService(
    IInversionRepository inversionRepository,
    IIndicadorRepository indicadorRepository,
    IInversionService inversionService) : IAnalisisFinancieroService
{
    public async Task<DashboardConsolidadoDto> ObtenerDashboardConsolidadoAsync()
    {
        var indicadoresTask = ObtenerResumenIndicadoresAsync();
        var portafolioTask = inversionService.ObtenerResumenPortafolioAsync();
        var depositosTask = ObtenerDepositosComparativaUfAsync();
        var ahorrosTask = ObtenerCuentasAhorroComparativaUfAsync();
        var fondosTask = ObtenerRankingFondosMutuosAsync();
        var radarTask = ObtenerRadarAccionesAsync();
        var rankingGlobalTask = ObtenerRankingGlobalInstrumentosAsync();

        await Task.WhenAll(indicadoresTask, portafolioTask, depositosTask, ahorrosTask, fondosTask, radarTask, rankingGlobalTask);

        return new DashboardConsolidadoDto
        {
            Indicadores = indicadoresTask.Result,
            Portafolio = portafolioTask.Result,
            DepositosVsUf = depositosTask.Result,
            CuentasAhorroVsUf = ahorrosTask.Result,
            RankingFondosMutuos = fondosTask.Result,
            RadarAcciones = radarTask.Result,
            RankingGlobal = rankingGlobalTask.Result,
            GeneradoUtc = DateTime.UtcNow
        };
    }

    public async Task<ResumenIndicadoresDto> ObtenerResumenIndicadoresAsync()
    {
        var indicadores = (await indicadorRepository.ObtenerIndicadoresRecientesAsync()).ToList();
        var comparativo = (await inversionRepository.ObtenerAnalisisComparativoAsync()).FirstOrDefault();

        static IndicadorEconomicoDto? Map(IEnumerable<IndicadorEconomico> list, string codigo)
        {
            var item = list.FirstOrDefault(x => x.Codigo.Equals(codigo, StringComparison.OrdinalIgnoreCase));
            return item is null ? null : new IndicadorEconomicoDto
            {
                Codigo = item.Codigo,
                Nombre = item.Nombre,
                UnidadMedida = item.UnidadMedida,
                Fecha = item.Fecha,
                Valor = item.Valor,
                VariacionDiaria = item.VariacionDiaria ?? 0m,
                Fuente = item.Fuente
            };
        }

        return new ResumenIndicadoresDto
        {
            Uf = Map(indicadores, "UF"),
            Tpm = Map(indicadores, "TPM"),
            Dolar = Map(indicadores, "DOLAR"),
            Ipc = Map(indicadores, "IPC"),
            VariacionUfAnualEstimada = Math.Round(comparativo?.VariacionUfAnual ?? 4.25m, 2),
            UltimaActualizacionUtc = DateTime.UtcNow
        };
    }

    public Task<List<DepositoPlazoComparativaDto>> ObtenerDepositosComparativaUfAsync() =>
        ObtenerRentaFijaComparativaPorTipoAsync("DEPOSITO_PLAZO");

    public Task<List<DepositoPlazoComparativaDto>> ObtenerCuentasAhorroComparativaUfAsync() =>
        ObtenerRentaFijaComparativaPorTipoAsync("CUENTA_AHORRO");

    private async Task<List<DepositoPlazoComparativaDto>> ObtenerRentaFijaComparativaPorTipoAsync(string tipoInstrumento)
    {
        var filas = await inversionRepository.ObtenerAnalisisComparativoAsync(tipoInstrumento);

        return filas.Select(f =>
        {
            var tasaNominal = f.TasaNominalAnual ?? 0m;
            var tasaAnualEquiv = f.Moneda.Equals("UF", StringComparison.OrdinalIgnoreCase)
                ? tasaNominal + f.VariacionUfAnual
                : tasaNominal;

            var tasaMensual = Math.Round(((decimal)Math.Pow((double)(1m + (tasaAnualEquiv / 100m)), 1.0 / 12.0) - 1m) * 100m, 3);
            var rentReal = f.Moneda.Equals("UF", StringComparison.OrdinalIgnoreCase)
                ? tasaNominal
                : CalcularRentabilidadRealFisher(tasaNominal, f.VariacionUfAnual);

            var spreadTpm = Math.Round(tasaAnualEquiv - f.TpmActual, 2);

            return new DepositoPlazoComparativaDto
            {
                InstrumentoId = f.InstrumentoId,
                Simbolo = f.Simbolo,
                TipoInstrumento = f.TipoInstrumento,
                Banco = f.Administradora ?? "Banco Chile",
                Nombre = f.Nombre,
                Serie = f.Serie,
                Moneda = f.Moneda,
                PlazoDias = f.PlazoDias ?? 365,
                TasaNominalAnual = Math.Round(tasaNominal, 2),
                TasaMensualEquivalente = tasaMensual,
                VariacionUfAnual = Math.Round(f.VariacionUfAnual, 2),
                TpmReferencia = Math.Round(f.TpmActual, 2),
                RentabilidadRealVsUf = Math.Round(rentReal, 2),
                SpreadSobreTpm = spreadTpm,
                SuperaInflacionUf = rentReal > 0m
            };
        })
        .OrderByDescending(d => d.RentabilidadRealVsUf)
        .ToList();
    }

    public async Task<SimularDepositoResponse> SimularDepositoPlazoVsUfAsync(SimularDepositoRequest request)
    {
        var indicadores = await ObtenerResumenIndicadoresAsync();
        var ufAnual = request.VariacionUfAnualProyectadaPct ?? indicadores.VariacionUfAnualEstimada;

        var fraccionAnio = request.PlazoDias / 365m;
        var interesNominal = Math.Round(request.MontoClp * (request.TasaNominalAnualPct / 100m) * fraccionAnio, 0);
        var montoFinalNominal = request.MontoClp + interesNominal;

        var inflacionPeriodoFactor = (decimal)Math.Pow((double)(1m + (ufAnual / 100m)), (double)fraccionAnio) - 1m;
        var perdidaPoderAdquisitivo = Math.Round(request.MontoClp * inflacionPeriodoFactor, 0);
        var gananciaReal = Math.Round(interesNominal - perdidaPoderAdquisitivo, 0);
        var rentRealAnualizada = CalcularRentabilidadRealFisher(request.TasaNominalAnualPct, ufAnual);

        var conviene = rentRealAnualizada > 0m;
        var veredicto = conviene
            ? $"Rentabilidad real positiva (+{rentRealAnualizada:F2}% anual sobre UF). Preserva y aumenta el poder adquisitivo."
            : $"Rentabilidad real negativa ({rentRealAnualizada:F2}% anual vs UF). Evalúe depósitos en UF o fondos deuda UF.";

        return new SimularDepositoResponse
        {
            MontoInicialClp = request.MontoClp,
            PlazoDias = request.PlazoDias,
            TasaNominalAnualPct = request.TasaNominalAnualPct,
            InteresGanadoNominalClp = interesNominal,
            MontoFinalNominalClp = montoFinalNominal,
            VariacionUfAnualAplicadaPct = Math.Round(ufAnual, 2),
            PerdidaPoderAdquisitivoUfClp = perdidaPoderAdquisitivo,
            GananciaRealClp = gananciaReal,
            RentabilidadRealAnualizadaPct = Math.Round(rentRealAnualizada, 2),
            ConvieneFrenteAUf = conviene,
            Veredicto = veredicto
        };
    }

    public async Task<List<FondoMutuoRankingDto>> ObtenerRankingFondosMutuosAsync()
    {
        var filas = await inversionRepository.ObtenerAnalisisComparativoAsync("FONDO_MUTUO");

        var calculados = filas.Select(f =>
        {
            var tac = f.TacAnual ?? 0m;
            var rentNetaTac = Math.Round(f.RentabilidadNominalAnualizada - tac, 2);
            var rentRealVsUf = Math.Round(CalcularRentabilidadRealFisher(rentNetaTac, f.VariacionUfAnual), 2);
            // Score de eficiencia: premia rentabilidad real y castiga TAC elevado
            var score = Math.Round((rentRealVsUf * 0.75m) - (tac * 1.50m) + (f.Rentabilidad30Dias * 0.25m), 2);

            return new FondoMutuoRankingDto
            {
                InstrumentoId = f.InstrumentoId,
                Simbolo = f.Simbolo,
                Nombre = f.Nombre,
                Administradora = f.Administradora ?? "AGF Chile",
                Serie = f.Serie ?? "Única",
                Moneda = f.Moneda,
                Categoria = f.Sector ?? "General",
                ValorCuotaActual = Math.Round(f.PrecioActual, 2),
                TacAnualPct = Math.Round(tac, 2),
                Rentabilidad30DiasPct = Math.Round(f.Rentabilidad30Dias, 2),
                RentabilidadPeriodoPct = Math.Round(f.RentabilidadNominalAnualizada, 2),
                RentabilidadNetaTacPct = rentNetaTac,
                RentabilidadRealVsUfPct = rentRealVsUf,
                ScoreEficiencia = score
            };
        })
        .OrderByDescending(x => x.ScoreEficiencia)
        .ToList();

        for (var i = 0; i < calculados.Count; i++)
        {
            calculados[i].Ranking = i + 1;
        }

        return calculados;
    }

    public async Task<List<RadarAccionDto>> ObtenerRadarAccionesAsync()
    {
        var filas = (await inversionRepository.ObtenerAnalisisComparativoAsync("ACCION")).ToList();
        var resultado = new List<RadarAccionDto>(filas.Count);

        foreach (var accion in filas)
        {
            var historico = (await inversionRepository.ObtenerHistoricoPreciosAsync(accion.InstrumentoId, null, 90))
                .OrderBy(h => h.Fecha)
                .ToList();

            var cierres = historico.Select(h => h.PrecioCierre).ToList();
            var precioActual = cierres.Count > 0 ? cierres[^1] : accion.PrecioActual;

            var sma20 = CalcularSma(cierres, 20);
            var sma50 = CalcularSma(cierres, 50);
            var rsi14 = CalcularRsi(cierres, 14);

            var (tendencia, senal, justificacion) = EvaluarSenalTecnica(precioActual, sma20, sma50, rsi14);

            // Construir serie técnica de los últimos 45 días para gráficos interactivos
            var serie = new List<PuntoSerieTecnicaDto>();
            var startIdx = Math.Max(0, historico.Count - 45);
            for (var i = startIdx; i < historico.Count; i++)
            {
                decimal? sma20Punto = i >= 19 ? Math.Round(cierres.Skip(i - 19).Take(20).Average(), 2) : null;
                decimal? sma50Punto = i >= 49 ? Math.Round(cierres.Skip(i - 49).Take(50).Average(), 2) : null;

                serie.Add(new PuntoSerieTecnicaDto
                {
                    Fecha = historico[i].Fecha,
                    PrecioCierre = Math.Round(historico[i].PrecioCierre, 2),
                    Sma20 = sma20Punto,
                    Sma50 = sma50Punto
                });
            }

            resultado.Add(new RadarAccionDto
            {
                InstrumentoId = accion.InstrumentoId,
                Simbolo = accion.Simbolo,
                Nombre = accion.Nombre,
                Mercado = accion.Mercado,
                Moneda = accion.Moneda,
                Sector = accion.Sector ?? "General",
                PrecioActual = Math.Round(precioActual, 2),
                Variacion30DiasPct = Math.Round(accion.Rentabilidad30Dias, 2),
                Sma20 = Math.Round(sma20, 2),
                Sma50 = Math.Round(sma50, 2),
                Rsi14 = Math.Round(rsi14, 2),
                TendenciaCruce = tendencia,
                SenalTecnica = senal,
                Justificacion = justificacion,
                RentabilidadRealVsUfPct = Math.Round(accion.RentabilidadRealVsUf, 2),
                SerieHistorica = serie
            });
        }

        return resultado
            .OrderBy(r => r.SenalTecnica switch
            {
                "COMPRA" => 1,
                "MANTENER" => 2,
                _ => 3
            })
            .ThenByDescending(r => r.RentabilidadRealVsUfPct)
            .ToList();
    }

    public async Task<List<RankingGlobalInstrumentoDto>> ObtenerRankingGlobalInstrumentosAsync()
    {
        var filas = await inversionRepository.ObtenerAnalisisComparativoAsync();

        var lista = filas.Select(f =>
        {
            var spreadTpm = Math.Round(f.RentabilidadNominalAnualizada - f.TpmActual, 2);
            var calificacion = f.RentabilidadRealVsUf switch
            {
                >= 8m => "SOBRESALIENTE",
                >= 2m => "ATRACTIVO",
                >= 0m => "DEFENSIVO",
                _ => "BAJO UF"
            };

            return new RankingGlobalInstrumentoDto
            {
                Simbolo = f.Simbolo,
                Nombre = f.Nombre,
                TipoInstrumento = f.TipoInstrumento,
                Mercado = f.Mercado,
                RentabilidadNominalPct = Math.Round(f.RentabilidadNominalAnualizada, 2),
                RentabilidadRealVsUfPct = Math.Round(f.RentabilidadRealVsUf, 2),
                SpreadVsTpmPct = spreadTpm,
                Calificacion = calificacion
            };
        })
        .OrderByDescending(x => x.RentabilidadRealVsUfPct)
        .ToList();

        for (var i = 0; i < lista.Count; i++)
        {
            lista[i].Posicion = i + 1;
        }

        return lista;
    }

    private static decimal CalcularRentabilidadRealFisher(decimal rentabilidadNominalPct, decimal inflacionUfPct)
    {
        var rNom = rentabilidadNominalPct / 100m;
        var rUf = inflacionUfPct / 100m;
        return (((1m + rNom) / (1m + rUf)) - 1m) * 100m;
    }

    private static decimal CalcularSma(IReadOnlyList<decimal> precios, int periodo)
    {
        if (precios.Count == 0) return 0m;
        var ventana = Math.Min(periodo, precios.Count);
        return precios.Skip(precios.Count - ventana).Take(ventana).Average();
    }

    private static decimal CalcularRsi(IReadOnlyList<decimal> precios, int periodo = 14)
    {
        if (precios.Count <= periodo) return 50m;

        decimal sumaGanancias = 0m;
        decimal sumaPerdidas = 0m;

        for (var i = 1; i <= periodo; i++)
        {
            var delta = precios[i] - precios[i - 1];
            if (delta > 0) sumaGanancias += delta;
            else sumaPerdidas += Math.Abs(delta);
        }

        var avgGanancia = sumaGanancias / periodo;
        var avgPerdida = sumaPerdidas / periodo;

        // Suavizado de Wilder para el resto de la serie
        for (var i = periodo + 1; i < precios.Count; i++)
        {
            var delta = precios[i] - precios[i - 1];
            var ganancia = delta > 0 ? delta : 0m;
            var perdida = delta < 0 ? Math.Abs(delta) : 0m;

            avgGanancia = ((avgGanancia * (periodo - 1)) + ganancia) / periodo;
            avgPerdida = ((avgPerdida * (periodo - 1)) + perdida) / periodo;
        }

        if (avgPerdida == 0m) return 100m;
        var rs = avgGanancia / avgPerdida;
        return 100m - (100m / (1m + rs));
    }

    private static (string Tendencia, string Senal, string Justificacion) EvaluarSenalTecnica(
        decimal precio,
        decimal sma20,
        decimal sma50,
        decimal rsi14)
    {
        var tendencia = sma20 > sma50 * 1.005m
            ? "ALCISTA"
            : sma20 < sma50 * 0.995m
                ? "BAJISTA"
                : "NEUTRAL";

        if (rsi14 >= 72m)
        {
            return (tendencia, "VENTA", $"Sobrecompra técnica (RSI {rsi14:F1} >= 72). Evaluar toma de utilidades.");
        }

        if (tendencia == "ALCISTA" && precio >= sma20 && rsi14 is >= 45m and < 72m)
        {
            return (tendencia, "COMPRA", $"Cruce dorado SMA20 > SMA50 con momentum saludable (RSI {rsi14:F1}).");
        }

        if (rsi14 <= 32m && tendencia != "BAJISTA")
        {
            return (tendencia, "COMPRA", $"Zona de sobreventa (RSI {rsi14:F1} <= 32) con potencial rebote técnico.");
        }

        if (tendencia == "BAJISTA" && precio < sma20 && rsi14 < 48m)
        {
            return (tendencia, "VENTA", $"Tendencia bajista SMA20 < SMA50 y precio bajo media móvil (RSI {rsi14:F1}).");
        }

        return (tendencia, "MANTENER", $"Consolidación lateral sin cruce decisivo (SMA20: {sma20:F2}, RSI: {rsi14:F1}).");
    }
}
