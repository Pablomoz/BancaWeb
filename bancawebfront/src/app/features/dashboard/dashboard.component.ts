import { CommonModule } from '@angular/common';
import { Component, OnInit, inject, signal } from '@angular/core';
import { Instrumento } from '../../core/models';
import { DashboardService } from '../../core/services/dashboard.service';
import { MercadoService } from '../../core/services/mercado.service';
import { PortafolioService } from '../../core/services/portafolio.service';
import { DepositosComparadorComponent } from './components/depositos-comparador/depositos-comparador.component';
import { FondosRankingComponent } from './components/fondos-ranking/fondos-ranking.component';
import { KpiCardsComponent } from './components/kpi-cards/kpi-cards.component';
import { PortafolioPanelComponent } from './components/portafolio-panel/portafolio-panel.component';
import { RadarAccionesComponent } from './components/radar-acciones/radar-acciones.component';

type TabDashboard = 'RESUMEN' | 'ACCIONES' | 'FONDOS' | 'DEPOSITOS';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [
    CommonModule,
    KpiCardsComponent,
    PortafolioPanelComponent,
    DepositosComparadorComponent,
    FondosRankingComponent,
    RadarAccionesComponent
  ],
  templateUrl: './dashboard.component.html',
  styleUrl: './dashboard.component.scss'
})
export class DashboardComponent implements OnInit {
  private readonly dashboardService = inject(DashboardService);
  private readonly portafolioService = inject(PortafolioService);
  private readonly mercadoService = inject(MercadoService);

  readonly dashboard = this.dashboardService.dashboard;
  readonly loading = this.dashboardService.loading;
  readonly error = this.dashboardService.error;

  readonly instrumentos = signal<Instrumento[]>([]);
  readonly tabActiva = signal<TabDashboard>('RESUMEN');
  readonly sincronizando = signal(false);
  readonly mensajeSync = signal<string | null>(null);

  ngOnInit(): void {
    this.recargarTodo();
  }

  recargarTodo(): void {
    this.dashboardService.cargarDashboard().subscribe({ error: () => {} });
    this.portafolioService.obtenerInstrumentos().subscribe({
      next: (list) => this.instrumentos.set(list),
      error: () => {}
    });
  }

  sincronizarMercado(): void {
    this.sincronizando.set(true);
    this.mensajeSync.set(null);

    this.mercadoService.sincronizarMercadoCompleto().subscribe({
      next: (res) => {
        this.sincronizando.set(false);
        this.mensajeSync.set(res.mensajes.join(' | '));
        this.recargarTodo();
      },
      error: () => {
        this.sincronizando.set(false);
        this.mensajeSync.set('No se pudo sincronizar fuentes externas. Verifique conectividad.');
      }
    });
  }
}
