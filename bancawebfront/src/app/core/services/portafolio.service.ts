import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable, map } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  ApiResponse,
  Instrumento,
  RegistrarInversionRequest,
  RegistrarInversionResponse,
  ResumenPortafolioDto
} from '../models';

@Injectable({ providedIn: 'root' })
export class PortafolioService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.apiBaseUrl}/portafolio`;

  obtenerPortafolio(tipoInstrumento?: string, mercado?: string): Observable<ResumenPortafolioDto> {
    let params = new HttpParams();
    if (tipoInstrumento) params = params.set('tipoInstrumento', tipoInstrumento);
    if (mercado) params = params.set('mercado', mercado);

    return this.http
      .get<ApiResponse<ResumenPortafolioDto>>(this.baseUrl, { params })
      .pipe(map((res) => res.datos));
  }

  obtenerInstrumentos(tipoInstrumento?: string, mercado?: string): Observable<Instrumento[]> {
    let params = new HttpParams();
    if (tipoInstrumento) params = params.set('tipoInstrumento', tipoInstrumento);
    if (mercado) params = params.set('mercado', mercado);

    return this.http
      .get<ApiResponse<Instrumento[]>>(`${this.baseUrl}/instrumentos`, { params })
      .pipe(map((res) => res.datos));
  }

  registrarInversion(request: RegistrarInversionRequest): Observable<RegistrarInversionResponse> {
    return this.http
      .post<ApiResponse<RegistrarInversionResponse>>(this.baseUrl, request)
      .pipe(map((res) => res.datos));
  }

  eliminarInversion(portafolioId: number): Observable<boolean> {
    return this.http
      .delete<ApiResponse<boolean>>(`${this.baseUrl}/${portafolioId}`)
      .pipe(map((res) => res.datos));
  }
}
