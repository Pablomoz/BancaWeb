import { CommonModule } from '@angular/common';
import {
  AfterViewInit,
  Component,
  ElementRef,
  OnDestroy,
  ViewChild,
  effect,
  input,
  signal
} from '@angular/core';
import Chart from 'chart.js/auto';
import { RadarAccionDto } from '../../../../core/models';

@Component({
  selector: 'app-radar-acciones',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="panel-card">
      <div class="panel-header">
        <div>
          <h2>Radar Técnico de Acciones (Chile &amp; EE. UU.)</h2>
          <p class="subtitle">Señales cuantitativas basadas en cruce de medias móviles SMA 20/50 y momento RSI 14.</p>
        </div>
        <div class="market-filters">
          <button type="button" class="chip-btn" [class.active]="filtroMercado() === 'ALL'" (click)="filtroMercado.set('ALL')">Todos</button>
          <button type="button" class="chip-btn" [class.active]="filtroMercado() === 'US'" (click)="filtroMercado.set('US')">EE. UU.</button>
          <button type="button" class="chip-btn" [class.active]="filtroMercado() === 'CL'" (click)="filtroMercado.set('CL')">Chile</button>
        </div>
      </div>

      <div class="radar-layout">
        <!-- Tabla de Radar -->
        <div class="table-wrapper">
          <table class="data-table">
            <thead>
              <tr>
                <th>Acción</th>
                <th>Mdo.</th>
                <th class="num">Precio</th>
                <th class="num">Var. 30D</th>
                <th class="num">SMA 20</th>
                <th class="num">SMA 50</th>
                <th class="num">RSI 14</th>
                <th>Señal</th>
              </tr>
            </thead>
            <tbody>
              @for (item of accionesFiltradas(); track item.instrumentoId) {
                <tr
                  class="clickable-row"
                  [class.selected-row]="seleccionada()?.simbolo === item.simbolo"
                  (click)="seleccionar(item)"
                >
                  <td>
                    <div class="primary-cell">{{ item.simbolo }}</div>
                    <div class="secondary-cell">{{ item.nombre }}</div>
                  </td>
                  <td><span class="badge-mkt">{{ item.mercado }}</span></td>
                  <td class="num strong">{{ item.moneda }} {{ item.precioActual | number:'1.2-2' }}</td>
                  <td class="num" [class.pos]="item.variacion30DiasPct >= 0" [class.neg]="item.variacion30DiasPct < 0">
                    {{ item.variacion30DiasPct >= 0 ? '+' : '' }}{{ item.variacion30DiasPct | number:'1.2-2' }}%
                  </td>
                  <td class="num">{{ item.sma20 | number:'1.2-2' }}</td>
                  <td class="num">{{ item.sma50 | number:'1.2-2' }}</td>
                  <td class="num">
                    <span [class.rsi-high]="item.rsi14 >= 70" [class.rsi-low]="item.rsi14 <= 32">
                      {{ item.rsi14 | number:'1.1-1' }}
                    </span>
                  </td>
                  <td>
                    <span
                      class="signal-badge"
                      [class.sig-buy]="item.senalTecnica === 'COMPRA'"
                      [class.sig-hold]="item.senalTecnica === 'MANTENER'"
                      [class.sig-sell]="item.senalTecnica === 'VENTA'"
                    >
                      {{ item.senalTecnica }}
                    </span>
                  </td>
                </tr>
              }
            </tbody>
          </table>
        </div>

        <!-- Gráfico Técnico Interactivo -->
        <div class="chart-side">
          @if (seleccionada(); as act) {
            <div class="chart-header">
              <div>
                <h3>{{ act.simbolo }} — {{ act.nombre }}</h3>
                <p class="justificacion">{{ act.justificacion }}</p>
              </div>
              <span
                class="signal-badge"
                [class.sig-buy]="act.senalTecnica === 'COMPRA'"
                [class.sig-hold]="act.senalTecnica === 'MANTENER'"
                [class.sig-sell]="act.senalTecnica === 'VENTA'"
              >
                {{ act.senalTecnica }}
              </span>
            </div>
          }
          <div class="canvas-box">
            <canvas #technicalCanvas></canvas>
          </div>
        </div>
      </div>
    </div>
  `,
  styles: [`
    .market-filters {
      display: flex;
      gap: 0.4rem;
    }
    .chip-btn {
      background: var(--bg-input);
      border: 1px solid var(--border-subtle);
      color: var(--text-muted);
      padding: 0.35rem 0.75rem;
      border-radius: 999px;
      font-size: 0.78rem;
      font-weight: 600;
      cursor: pointer;
    }
    .chip-btn.active {
      background: var(--accent-blue);
      border-color: var(--accent-blue);
      color: #fff;
    }
    .radar-layout {
      display: grid;
      grid-template-columns: 1.25fr 1fr;
      gap: 1.25rem;
      align-items: start;
    }
    @media (max-width: 1100px) {
      .radar-layout { grid-template-columns: 1fr; }
    }
    .clickable-row { cursor: pointer; }
    .selected-row { background: rgba(59, 130, 246, 0.14) !important; }
    .badge-mkt {
      font-size: 0.7rem;
      font-weight: 700;
      padding: 0.14rem 0.42rem;
      border-radius: 5px;
      background: rgba(148, 163, 184, 0.16);
      color: #e2e8f0;
    }
    .signal-badge {
      font-size: 0.72rem;
      font-weight: 700;
      padding: 0.22rem 0.58rem;
      border-radius: 999px;
      letter-spacing: 0.03em;
    }
    .sig-buy { background: rgba(16, 185, 129, 0.2); color: #34d399; border: 1px solid rgba(16, 185, 129, 0.4); }
    .sig-hold { background: rgba(245, 158, 11, 0.2); color: #fbbf24; border: 1px solid rgba(245, 158, 11, 0.4); }
    .sig-sell { background: rgba(239, 68, 68, 0.2); color: #f87171; border: 1px solid rgba(239, 68, 68, 0.4); }
    .rsi-high { color: #f87171; font-weight: 700; }
    .rsi-low { color: #34d399; font-weight: 700; }
    .chart-side {
      background: rgba(15, 23, 42, 0.55);
      border: 1px solid var(--border-subtle);
      border-radius: 12px;
      padding: 1rem;
    }
    .chart-header {
      display: flex;
      justify-content: space-between;
      align-items: flex-start;
      gap: 0.75rem;
      margin-bottom: 0.85rem;
    }
    .chart-header h3 { margin: 0; font-size: 0.96rem; color: var(--text-primary); }
    .justificacion { margin: 0.3rem 0 0; font-size: 0.78rem; color: var(--text-muted); }
    .canvas-box { position: relative; height: 280px; width: 100%; }
  `]
})
export class RadarAccionesComponent implements AfterViewInit, OnDestroy {
  @ViewChild('technicalCanvas') technicalCanvas?: ElementRef<HTMLCanvasElement>;

  readonly acciones = input<RadarAccionDto[]>([]);
  readonly filtroMercado = signal<'ALL' | 'CL' | 'US'>('ALL');
  readonly seleccionada = signal<RadarAccionDto | null>(null);

  private chart: Chart | null = null;
  private viewReady = false;

  constructor() {
    effect(() => {
      const list = this.acciones();
      if (list.length > 0 && (!this.seleccionada() || !list.some((x) => x.simbolo === this.seleccionada()?.simbolo))) {
        this.seleccionada.set(list[0]);
      }
      if (this.viewReady) {
        queueMicrotask(() => this.renderChart());
      }
    });

    effect(() => {
      const act = this.seleccionada();
      if (act && this.viewReady) {
        queueMicrotask(() => this.renderChart());
      }
    });
  }

  accionesFiltradas(): RadarAccionDto[] {
    const mkt = this.filtroMercado();
    return mkt === 'ALL' ? this.acciones() : this.acciones().filter((a) => a.mercado === mkt);
  }

  seleccionar(accion: RadarAccionDto): void {
    this.seleccionada.set(accion);
  }

  ngAfterViewInit(): void {
    this.viewReady = true;
    this.renderChart();
  }

  ngOnDestroy(): void {
    this.chart?.destroy();
  }

  private renderChart(): void {
    const canvas = this.technicalCanvas?.nativeElement;
    const accion = this.seleccionada();
    if (!canvas || !accion || accion.serieHistorica.length === 0) return;

    this.chart?.destroy();

    const labels = accion.serieHistorica.map((p) => p.fecha.slice(5, 10));
    const precios = accion.serieHistorica.map((p) => p.precioCierre);
    const sma20 = accion.serieHistorica.map((p) => p.sma20);
    const sma50 = accion.serieHistorica.map((p) => p.sma50);

    this.chart = new Chart(canvas, {
      type: 'line',
      data: {
        labels,
        datasets: [
          {
            label: `Precio (${accion.moneda})`,
            data: precios,
            borderColor: '#38bdf8',
            backgroundColor: 'rgba(56, 189, 248, 0.12)',
            borderWidth: 2,
            pointRadius: 0,
            fill: true,
            tension: 0.25
          },
          {
            label: 'SMA 20',
            data: sma20,
            borderColor: '#34d399',
            borderWidth: 1.7,
            pointRadius: 0,
            borderDash: [4, 3],
            tension: 0.2
          },
          {
            label: 'SMA 50',
            data: sma50,
            borderColor: '#f59e0b',
            borderWidth: 1.7,
            pointRadius: 0,
            tension: 0.2
          }
        ]
      },
      options: {
        responsive: true,
        maintainAspectRatio: false,
        interaction: { mode: 'index', intersect: false },
        plugins: {
          legend: {
            labels: { color: '#cbd5e1', font: { size: 11 } }
          }
        },
        scales: {
          x: {
            ticks: { color: '#94a3b8', maxTicksLimit: 8 },
            grid: { color: 'rgba(148, 163, 184, 0.08)' }
          },
          y: {
            ticks: { color: '#94a3b8' },
            grid: { color: 'rgba(148, 163, 184, 0.08)' }
          }
        }
      }
    });
  }
}
