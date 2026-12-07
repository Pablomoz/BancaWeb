export interface IndicadorEconomicoDto {
  codigo: 'UF' | 'TPM' | 'DOLAR' | 'IPC' | string;
  nombre: string;
  unidadMedida: string;
  fecha: string;
  valor: number;
  variacionDiaria: number;
  fuente: string;
}

export interface ResumenIndicadoresDto {
  uf: IndicadorEconomicoDto | null;
  tpm: IndicadorEconomicoDto | null;
  dolar: IndicadorEconomicoDto | null;
  ipc: IndicadorEconomicoDto | null;
  variacionUfAnualEstimada: number;
  ultimaActualizacionUtc: string;
}
