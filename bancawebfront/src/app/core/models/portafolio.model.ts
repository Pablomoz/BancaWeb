export type TipoInstrumento = 'ACCION' | 'FONDO_MUTUO' | 'DEPOSITO_PLAZO' | 'CUENTA_AHORRO';
export type Mercado = 'CL' | 'US';
export type Moneda = 'CLP' | 'USD' | 'UF';

export interface Instrumento {
  instrumentoId: number;
  simbolo: string;
  nombre: string;
  tipoInstrumento: TipoInstrumento;
  mercado: Mercado;
  moneda: Moneda;
  administradora: string | null;
  serie: string | null;
  tacAnual: number | null;
  tasaNominalAnual: number | null;
  plazoDias: number | null;
  sector: string | null;
  activo: boolean;
  fechaCreacion: string;
}

export interface PortafolioItemDto {
  portafolioId: number;
  instrumentoId: number;
  simbolo: string;
  nombreInstrumento: string;
  tipoInstrumento: TipoInstrumento;
  mercado: Mercado;
  moneda: Moneda;
  administradora: string | null;
  serie: string | null;
  tacAnual: number | null;
  sector: string | null;
  fechaCompra: string;
  cantidad: number;
  precioCompra: number;
  monedaCompra: Moneda;
  montoInvertido: number;
  precioActual: number;
  fechaPrecioActual: string | null;
  valorActualMonedaOrigen: number;
  montoInvertidoClp: number;
  valorActualClp: number;
  gananciaPerdidaClp: number;
  rentabilidadNominalPct: number;
  rentabilidadRealVsUfPct: number;
  pesoPortafolioPct: number;
  tasaPactada: number | null;
  plazoDias: number | null;
  fechaVencimiento: string | null;
  notas: string | null;
}

export interface DistribucionTipoDto {
  tipoInstrumento: TipoInstrumento;
  etiqueta: string;
  valorActualClp: number;
  porcentaje: number;
}

export interface ResumenPortafolioDto {
  totalInvertidoClp: number;
  valorActualTotalClp: number;
  gananciaPerdidaTotalClp: number;
  rentabilidadNominalTotalPct: number;
  rentabilidadRealVsUfPct: number;
  variacionUfReferenciaPct: number;
  cantidadPosiciones: number;
  distribucionPorTipo: DistribucionTipoDto[];
  posiciones: PortafolioItemDto[];
}

export interface RegistrarInversionRequest {
  instrumentoId: number;
  fechaCompra: string;
  cantidad: number;
  precioCompra: number;
  monedaCompra: Moneda;
  tasaPactada?: number | null;
  plazoDias?: number | null;
  notas?: string | null;
}

export interface RegistrarInversionResponse {
  portafolioId: number;
  instrumentoId: number;
  simbolo: string;
  nombreInstrumento: string;
  tipoInstrumento: TipoInstrumento;
  mercado: Mercado;
  moneda: Moneda;
  fechaCompra: string;
  cantidad: number;
  precioCompra: number;
  monedaCompra: Moneda;
  montoInvertido: number;
  tasaPactada: number | null;
  plazoDias: number | null;
  fechaVencimiento: string | null;
  notas: string | null;
  fechaRegistro: string;
}
