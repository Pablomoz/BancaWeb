import { Injectable, inject, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, catchError, map, tap, throwError } from 'rxjs';
import { environment } from '../../../environments/environment';
import { ApiResponse, DashboardConsolidadoDto } from '../models';

@Injectable({ providedIn: 'root' })
export class DashboardService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.apiBaseUrl}/dashboard`;

  readonly dashboard = signal<DashboardConsolidadoDto | null>(null);
  readonly loading = signal<boolean>(false);
  readonly error = signal<string | null>(null);

  cargarDashboard(): Observable<DashboardConsolidadoDto> {
    this.loading.set(true);
    this.error.set(null);

    return this.http.get<ApiResponse<DashboardConsolidadoDto>>(this.baseUrl).pipe(
      map((res) => res.datos),
      tap((data) => {
        this.dashboard.set(data);
        this.loading.set(false);
      }),
      catchError((err) => {
        const msg = err?.error?.mensaje ?? 'No fue posible conectar con BancaWeb API (verifique que el backend .NET 9 esté activo en localhost:5150).';
        this.error.set(msg);
        this.loading.set(false);
        return throwError(() => new Error(msg));
      })
    );
  }
}
