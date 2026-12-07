import { ResumenIndicadoresDto } from './indicador.model';
import { Mercado, Moneda, ResumenPortafolioDto, TipoInstrumento } from './portafolio.model';

export interface DepositoPlazoComparativaDto {
  instrumentoId: number;
  simbolo: string;
  tipoInstrumento: TipoInstrumento;
  banco: string;
  nombre: string;
  serie: string | null;
  moneda: Moneda;
  plazoDias: number;
  tasaNominalAnual: number;
  tasaMensualEquivalente: number;
  variacionUfAnual: number;
  tpmReferencia: number;
  rentabilidadRealVsUf: number;
  spreadSobreTpm: number;
  superaInflacionUf: boolean;
}

export interface SimularDepositoRequest {
  montoClp: number;
  plazoDias: number;
  tasaNominalAnualPct: number;
  variacionUfAnualProyectadaPct?: number | null;
}

export interface SimularDepositoResponse {
  montoInicialClp: number;
  plazoDias: number;
  tasaNominalAnualPct: number;
  interesGanadoNominalClp: number;
  montoFinalNominalClp: number;
  variacionUfAnualAplicadaPct: number;
  perdidaPoderAdquisitivoUfClp: number;
  gananciaRealClp: number;
  rentabilidadRealAnualizadaPct: number;
  convieneFrenteAUf: boolean;
  veredicto: string;
}

export interface FondoMutuoRankingDto {
  ranking: number;
  instrumentoId: number;
  simbolo: string;
  nombre: string;
  administradora: string;
  serie: string;
  moneda: Moneda;
  categoria: string;
  valorCuotaActual: number;
  tacAnualPct: number;
  rentabilidad30DiasPct: number;
  rentabilidadPeriodoPct: number;
  rentabilidadNetaTacPct: number;
  rentabilidadRealVsUfPct: number;
  scoreEficiencia: number;
}

export interface PuntoSerieTecnicaDto {
  fecha: string;
  precioCierre: number;
  sma20: number | null;
  sma50: number | null;
}

export type SenalTecnica = 'COMPRA' | 'MANTENER' | 'VENTA';
export type TendenciaCruce = 'ALCISTA' | 'BAJISTA' | 'NEUTRAL';

export interface RadarAccionDto {
  instrumentoId: number;
  simbolo: string;
  nombre: string;
  mercado: Mercado;
  moneda: Moneda;
  sector: string;
  precioActual: number;
  variacion30DiasPct: number;
  sma20: number;
  sma50: number;
  rsi14: number;
  tendenciaCruce: TendenciaCruce;
  senalTecnica: SenalTecnica;
  justificacion: string;
  rentabilidadRealVsUfPct: number;
  serieHistorica: PuntoSerieTecnicaDto[];
}

export interface RankingGlobalInstrumentoDto {
  posicion: number;
  simbolo: string;
  nombre: string;
  tipoInstrumento: TipoInstrumento;
  mercado: Mercado;
  rentabilidadNominalPct: number;
  rentabilidadRealVsUfPct: number;
  spreadVsTpmPct: number;
  calificacion: string;
}

export interface SincronizacionMercadoResultadoDto {
  mindicadorSincronizado: boolean;
  indicadoresActualizados: number;
  accionesActualizadas: number;
  fondosMutuosActualizados: number;
  mensajes: string[];
  fechaEjecucionUtc: string;
}

export interface DashboardConsolidadoDto {
  indicadores: ResumenIndicadoresDto;
  portafolio: ResumenPortafolioDto;
  depositosVsUf: DepositoPlazoComparativaDto[];
  cuentasAhorroVsUf: DepositoPlazoComparativaDto[];
  rankingFondosMutuos: FondoMutuoRankingDto[];
  radarAcciones: RadarAccionDto[];
  rankingGlobal: RankingGlobalInstrumentoDto[];
  generadoUtc: string;
}
