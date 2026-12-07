import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, map } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  ApiResponse,
  DepositoPlazoComparativaDto,
  FondoMutuoRankingDto,
  RadarAccionDto,
  RankingGlobalInstrumentoDto,
  SimularDepositoRequest,
  SimularDepositoResponse
} from '../models';

@Injectable({ providedIn: 'root' })
export class AnalisisService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.apiBaseUrl}/analisis`;

  obtenerDepositosVsUf(): Observable<DepositoPlazoComparativaDto[]> {
    return this.http
      .get<ApiResponse<DepositoPlazoComparativaDto[]>>(`${this.baseUrl}/depositos-vs-uf`)
      .pipe(map((res) => res.datos));
  }

  simularDepositoVsUf(request: SimularDepositoRequest): Observable<SimularDepositoResponse> {
    return this.http
      .post<ApiResponse<SimularDepositoResponse>>(`${this.baseUrl}/depositos-vs-uf/simular`, request)
      .pipe(map((res) => res.datos));
  }

  obtenerRankingFondosMutuos(): Observable<FondoMutuoRankingDto[]> {
    return this.http
      .get<ApiResponse<FondoMutuoRankingDto[]>>(`${this.baseUrl}/fondos-mutuos`)
      .pipe(map((res) => res.datos));
  }

  obtenerRadarAcciones(): Observable<RadarAccionDto[]> {
    return this.http
      .get<ApiResponse<RadarAccionDto[]>>(`${this.baseUrl}/radar-acciones`)
      .pipe(map((res) => res.datos));
  }

  obtenerRankingGlobal(): Observable<RankingGlobalInstrumentoDto[]> {
    return this.http
      .get<ApiResponse<RankingGlobalInstrumentoDto[]>>(`${this.baseUrl}/ranking-global`)
      .pipe(map((res) => res.datos));
  }
}
