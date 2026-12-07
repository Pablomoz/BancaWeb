import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, map } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  ApiResponse,
  ResumenIndicadoresDto,
  SincronizacionMercadoResultadoDto
} from '../models';

@Injectable({ providedIn: 'root' })
export class MercadoService {
  private readonly http = inject(HttpClient);
  private readonly apiBaseUrl = environment.apiBaseUrl;

  sincronizarIndicadores(): Observable<ResumenIndicadoresDto> {
    return this.http
      .post<ApiResponse<ResumenIndicadoresDto>>(`${this.apiBaseUrl}/indicadores/sincronizar`, {})
      .pipe(map((res) => res.datos));
  }

  sincronizarMercadoCompleto(): Observable<SincronizacionMercadoResultadoDto> {
    return this.http
      .post<ApiResponse<SincronizacionMercadoResultadoDto>>(`${this.apiBaseUrl}/mercado/sincronizar`, {})
      .pipe(map((res) => res.datos));
  }
}
