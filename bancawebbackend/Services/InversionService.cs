using BancaWeb.Api.DTOs;
using BancaWeb.Api.Interfaces;
using BancaWeb.Api.Models;

namespace BancaWeb.Api.Services;

/// <summary>
/// Servicio de negocio para la gestión de portafolio, instrumentos e histórico de precios.
/// </summary>
public sealed class InversionService(
    IInversionRepository inversionRepository,
    IIndicadorRepository indicadorRepository) : IInversionService
{
    private const decimal VariacionUfAnualDefaultPct = 4.25m;

    public async Task<IEnumerable<Instrumento>> ObtenerInstrumentosAsync(string? tipoInstrumento = null, string? mercado = null)
    {
        return await inversionRepository.ObtenerInstrumentosAsync(tipoInstrumento, mercado);
    }

    public async Task<ResumenPortafolioDto> ObtenerResumenPortafolioAsync(string? tipoInstrumento = null, string? mercado = null)
    {
        var posiciones = (await inversionRepository.ObtenerPortafolioAsync(tipoInstrumento, mercado)).ToList();
        var comparativo = (await inversionRepository.ObtenerAnalisisComparativoAsync()).FirstOrDefault();
        var variacionUfAnualPct = comparativo?.VariacionUfAnual > 0
            ? comparativo.VariacionUfAnual
            : VariacionUfAnualDefaultPct;

        var totalInvertidoClp = posiciones.Sum(p => p.MontoInvertidoClp);
        var valorActualTotalClp = posiciones.Sum(p => p.ValorActualClp);

        foreach (var item in posiciones)
        {
            item.GananciaPerdidaClp = Math.Round(item.ValorActualClp - item.MontoInvertidoClp, 2);

            var rentabilidadNominal = item.MontoInvertidoClp > 0
                ? ((item.ValorActualClp - item.MontoInvertidoClp) / item.MontoInvertidoClp) * 100m
                : 0m;
            item.RentabilidadNominalPct = Math.Round(rentabilidadNominal, 2);

            // Ajuste proporcional de UF según días transcurridos desde la compra
            var diasTenencia = Math.Max(1, (DateTime.Today - item.FechaCompra.Date).Days);
            var ufProporcional = variacionUfAnualPct * (diasTenencia / 365m);
            var rentabilidadReal = (((1m + (rentabilidadNominal / 100m)) / (1m + (ufProporcional / 100m))) - 1m) * 100m;
            item.RentabilidadRealVsUfPct = Math.Round(rentabilidadReal, 2);

            item.PesoPortafolioPct = valorActualTotalClp > 0
                ? Math.Round((item.ValorActualClp / valorActualTotalClp) * 100m, 2)
                : 0m;
        }

        var gananciaTotal = Math.Round(valorActualTotalClp - totalInvertidoClp, 2);
        var rentNominalTotal = totalInvertidoClp > 0
            ? Math.Round(((valorActualTotalClp - totalInvertidoClp) / totalInvertidoClp) * 100m, 2)
            : 0m;

        var rentRealTotal = Math.Round(
            (((1m + (rentNominalTotal / 100m)) / (1m + (variacionUfAnualPct / 100m))) - 1m) * 100m,
            2);

        var distribucion = posiciones
            .GroupBy(p => p.TipoInstrumento)
            .Select(g =>
            {
                var valorGrupo = g.Sum(x => x.ValorActualClp);
                return new DistribucionTipoDto
                {
                    TipoInstrumento = g.Key,
                    Etiqueta = g.Key switch
                    {
                        "ACCION" => "Acciones (CL / EE. UU.)",
                        "FONDO_MUTUO" => "Fondos Mutuos",
                        "DEPOSITO_PLAZO" => "Depósitos a Plazo",
                        "CUENTA_AHORRO" => "Cuentas de Ahorro",
                        _ => g.Key
                    },
                    ValorActualClp = Math.Round(valorGrupo, 2),
                    Porcentaje = valorActualTotalClp > 0
                        ? Math.Round((valorGrupo / valorActualTotalClp) * 100m, 2)
                        : 0m
                };
            })
            .OrderByDescending(d => d.ValorActualClp)
            .ToList();

        // Asegurar lectura reciente de indicadores para consistencia
        _ = await indicadorRepository.ObtenerIndicadoresRecientesAsync();

        return new ResumenPortafolioDto
        {
            TotalInvertidoClp = Math.Round(totalInvertidoClp, 2),
            ValorActualTotalClp = Math.Round(valorActualTotalClp, 2),
            GananciaPerdidaTotalClp = gananciaTotal,
            RentabilidadNominalTotalPct = rentNominalTotal,
            RentabilidadRealVsUfPct = rentRealTotal,
            VariacionUfReferenciaPct = Math.Round(variacionUfAnualPct, 2),
            CantidadPosiciones = posiciones.Count,
            DistribucionPorTipo = distribucion,
            Posiciones = posiciones
        };
    }

    public async Task<RegistrarInversionResponse> RegistrarInversionAsync(RegistrarInversionRequest request)
    {
        return await inversionRepository.RegistrarInversionAsync(request);
    }

    public async Task<bool> EliminarInversionAsync(int portafolioId)
    {
        return await inversionRepository.EliminarInversionAsync(portafolioId);
    }

    public async Task<HistoricoPrecio> GuardarHistoricoPrecioAsync(GuardarHistoricoPrecioRequest request)
    {
        return await inversionRepository.GuardarHistoricoPrecioAsync(request);
    }

    public async Task<IEnumerable<HistoricoPrecio>> ObtenerHistoricoPreciosAsync(string simbolo, int dias = 120)
    {
        var datos = await inversionRepository.ObtenerHistoricoPreciosAsync(null, simbolo, dias);
        return datos.OrderBy(h => h.Fecha);
    }
}
