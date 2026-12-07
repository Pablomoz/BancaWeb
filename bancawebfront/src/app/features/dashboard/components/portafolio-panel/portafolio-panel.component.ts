import { CommonModule } from '@angular/common';
import {
  AfterViewInit,
  Component,
  ElementRef,
  OnDestroy,
  ViewChild,
  effect,
  inject,
  input,
  output,
  signal
} from '@angular/core';
import { FormsModule } from '@angular/forms';
import Chart from 'chart.js/auto';
import {
  Instrumento,
  Moneda,
  RankingGlobalInstrumentoDto,
  RegistrarInversionRequest,
  ResumenPortafolioDto
} from '../../../../core/models';
import { PortafolioService } from '../../../../core/services/portafolio.service';

@Component({
  selector: 'app-portafolio-panel',
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
    <div class="charts-grid">
      <!-- Distribución de Portafolio -->
      <div class="panel-card">
        <div class="panel-header">
          <div>
            <h2>Distribución del Portafolio</h2>
            <p class="subtitle">Participación valorizada en CLP por clase de activo.</p>
          </div>
        </div>
        <div class="chart-box">
          <canvas #allocationCanvas></canvas>
        </div>
      </div>

      <!-- Comparativa Rentabilidad Real vs UF -->
      <div class="panel-card">
        <div class="panel-header">
          <div>
            <h2>Ranking Rentabilidad Real vs. UF</h2>
            <p class="subtitle">Top instrumentos (Acciones, Fondos Mutuos y DAP) descontando inflación UF.</p>
          </div>
        </div>
        <div class="chart-box">
          <canvas #rankingCanvas></canvas>
        </div>
      </div>
    </div>

    <!-- Tabla de Posiciones + Registro -->
    <div class="panel-card" style="margin-top: 1.25rem;">
      <div class="panel-header">
        <div>
          <h2>Posiciones Consolidadas del Portafolio</h2>
          <p class="subtitle">Valuación en tiempo real en CLP con rentabilidad nominal y real frente a UF.</p>
        </div>
        <button type="button" class="btn-primary" (click)="mostrarFormulario.set(!mostrarFormulario())">
          {{ mostrarFormulario() ? 'Cerrar Formulario' : '+ Nueva Inversión' }}
        </button>
      </div>

      @if (mostrarFormulario()) {
        <form class="new-inv-form" (ngSubmit)="registrar()">
          <label>
            <span>Instrumento</span>
            <select name="instrumentoId" [(ngModel)]="form.instrumentoId" (ngModelChange)="onInstrumentoChange($event)" required>
              @for (inst of instrumentos(); track inst.instrumentoId) {
                <option [ngValue]="inst.instrumentoId">{{ inst.simbolo }} — {{ inst.nombre }} ({{ inst.moneda }})</option>
              }
            </select>
          </label>
          <label>
            <span>Fecha Compra</span>
            <input type="date" name="fechaCompra" [(ngModel)]="form.fechaCompra" required />
          </label>
          <label>
            <span>Cantidad</span>
            <input type="number" name="cantidad" [(ngModel)]="form.cantidad" min="0.0001" step="any" required />
          </label>
          <label>
            <span>Precio Compra</span>
            <input type="number" name="precioCompra" [(ngModel)]="form.precioCompra" min="0.0001" step="any" required />
          </label>
          <label>
            <span>Moneda</span>
            <select name="monedaCompra" [(ngModel)]="form.monedaCompra">
              <option value="CLP">CLP</option>
              <option value="USD">USD</option>
              <option value="UF">UF</option>
            </select>
          </label>
          <label>
            <span>Notas</span>
            <input type="text" name="notas" [(ngModel)]="form.notas" placeholder="Opcional" />
          </label>
          <button type="submit" class="btn-primary" [disabled]="guardando()">
            {{ guardando() ? 'Guardando...' : 'Guardar en SQL Server' }}
          </button>
        </form>
      }

      <div class="table-wrapper">
        <table class="data-table">
          <thead>
            <tr>
              <th>Instrumento</th>
              <th>Tipo</th>
              <th class="num">Cantidad</th>
              <th class="num">Invertido CLP</th>
              <th class="num">Valor Actual CLP</th>
              <th class="num">G/P CLP</th>
              <th class="num">Rent. Nom.</th>
              <th class="num">Real vs UF</th>
              <th class="num">Peso</th>
              <th></th>
            </tr>
          </thead>
          <tbody>
            @for (pos of portafolio()?.posiciones ?? []; track pos.portafolioId) {
              <tr>
                <td>
                  <div class="primary-cell">{{ pos.simbolo }} <small>({{ pos.mercado }})</small></div>
                  <div class="secondary-cell">{{ pos.nombreInstrumento }}</div>
                </td>
                <td><span class="chip-tipo">{{ etiquetaTipo(pos.tipoInstrumento) }}</span></td>
                <td class="num">{{ pos.cantidad | number:'1.0-4' }}</td>
                <td class="num">\${{ pos.montoInvertidoClp | number:'1.0-0' }}</td>
                <td class="num strong">\${{ pos.valorActualClp | number:'1.0-0' }}</td>
                <td class="num" [class.pos]="pos.gananciaPerdidaClp >= 0" [class.neg]="pos.gananciaPerdidaClp < 0">
                  {{ pos.gananciaPerdidaClp >= 0 ? '+' : '' }}\${{ pos.gananciaPerdidaClp | number:'1.0-0' }}
                </td>
                <td class="num" [class.pos]="pos.rentabilidadNominalPct >= 0" [class.neg]="pos.rentabilidadNominalPct < 0">
                  {{ pos.rentabilidadNominalPct >= 0 ? '+' : '' }}{{ pos.rentabilidadNominalPct | number:'1.2-2' }}%
                </td>
                <td class="num strong" [class.pos]="pos.rentabilidadRealVsUfPct >= 0" [class.neg]="pos.rentabilidadRealVsUfPct < 0">
                  {{ pos.rentabilidadRealVsUfPct >= 0 ? '+' : '' }}{{ pos.rentabilidadRealVsUfPct | number:'1.2-2' }}%
                </td>
                <td class="num">{{ pos.pesoPortafolioPct | number:'1.1-1' }}%</td>
                <td>
                  <button type="button" class="btn-del" title="Eliminar posición" (click)="eliminar(pos.portafolioId)">✕</button>
                </td>
              </tr>
            }
          </tbody>
        </table>
      </div>
    </div>
  `,
  styles: [`
    .charts-grid {
      display: grid;
      grid-template-columns: 1fr 1.45fr;
      gap: 1.25rem;
    }
    @media (max-width: 1024px) {
      .charts-grid { grid-template-columns: 1fr; }
    }
    .chart-box {
      position: relative;
      height: 270px;
      width: 100%;
    }
    .new-inv-form {
      display: grid;
      grid-template-columns: repeat(auto-fit, minmax(160px, 1fr));
      gap: 0.75rem;
      align-items: end;
      background: rgba(15, 23, 42, 0.55);
      border: 1px solid var(--border-subtle);
      border-radius: 10px;
      padding: 1rem;
      margin-bottom: 1rem;
    }
    .new-inv-form label {
      display: flex;
      flex-direction: column;
      gap: 0.3rem;
      font-size: 0.75rem;
      color: var(--text-muted);
    }
    .new-inv-form input, .new-inv-form select {
      background: var(--bg-input);
      border: 1px solid var(--border-subtle);
      border-radius: 8px;
      padding: 0.48rem 0.6rem;
      color: var(--text-primary);
    }
    .chip-tipo {
      font-size: 0.72rem;
      font-weight: 600;
      padding: 0.16rem 0.5rem;
      border-radius: 6px;
      background: rgba(59, 130, 246, 0.15);
      color: #93c5fd;
    }
    .btn-del {
      background: transparent;
      border: 1px solid rgba(239, 68, 68, 0.35);
      color: #f87171;
      border-radius: 6px;
      padding: 0.2rem 0.45rem;
      cursor: pointer;
      font-size: 0.75rem;
    }
    .btn-del:hover { background: rgba(239, 68, 68, 0.2); }
  `]
})
export class PortafolioPanelComponent implements AfterViewInit, OnDestroy {
  @ViewChild('allocationCanvas') allocationCanvas?: ElementRef<HTMLCanvasElement>;
  @ViewChild('rankingCanvas') rankingCanvas?: ElementRef<HTMLCanvasElement>;

  private readonly portafolioService = inject(PortafolioService);

  readonly portafolio = input<ResumenPortafolioDto | null>(null);
  readonly rankingGlobal = input<RankingGlobalInstrumentoDto[]>([]);
  readonly instrumentos = input<Instrumento[]>([]);
  readonly portafolioActualizado = output<void>();

  readonly mostrarFormulario = signal(false);
  readonly guardando = signal(false);

  form: RegistrarInversionRequest = {
    instrumentoId: 1,
    fechaCompra: new Date().toISOString().slice(0, 10),
    cantidad: 10,
    precioCompra: 100,
    monedaCompra: 'CLP',
    notas: ''
  };

  private allocationChart: Chart | null = null;
  private rankingChart: Chart | null = null;
  private viewReady = false;

  constructor() {
    effect(() => {
      const insts = this.instrumentos();
      if (insts.length > 0 && !insts.some((x) => x.instrumentoId === this.form.instrumentoId)) {
        this.form.instrumentoId = insts[0].instrumentoId;
        this.form.monedaCompra = insts[0].moneda;
      }
    });

    effect(() => {
      this.portafolio();
      this.rankingGlobal();
      if (this.viewReady) {
        queueMicrotask(() => this.renderCharts());
      }
    });
  }

  ngAfterViewInit(): void {
    this.viewReady = true;
    this.renderCharts();
  }

  ngOnDestroy(): void {
    this.allocationChart?.destroy();
    this.rankingChart?.destroy();
  }

  onInstrumentoChange(id: number): void {
    const found = this.instrumentos().find((x) => x.instrumentoId === Number(id));
    if (found) {
      this.form.monedaCompra = found.moneda as Moneda;
      this.form.tasaPactada = found.tasaNominalAnual;
      this.form.plazoDias = found.plazoDias;
    }
  }

  registrar(): void {
    this.guardando.set(true);
    this.portafolioService.registrarInversion(this.form).subscribe({
      next: () => {
        this.guardando.set(false);
        this.mostrarFormulario.set(false);
        this.portafolioActualizado.emit();
      },
      error: () => {
        this.guardando.set(false);
      }
    });
  }

  eliminar(portafolioId: number): void {
    this.portafolioService.eliminarInversion(portafolioId).subscribe({
      next: () => this.portafolioActualizado.emit()
    });
  }

  etiquetaTipo(tipo: string): string {
    if (tipo === 'ACCION') return 'Acción';
    if (tipo === 'FONDO_MUTUO') return 'Fondo Mutuo';
    if (tipo === 'DEPOSITO_PLAZO') return 'Depósito a Plazo';
    if (tipo === 'CUENTA_AHORRO') return 'Cuenta de Ahorro';
    return tipo;
  }

  private renderCharts(): void {
    this.renderAllocationChart();
    this.renderRankingChart();
  }

  private renderAllocationChart(): void {
    const canvas = this.allocationCanvas?.nativeElement;
    const dist = this.portafolio()?.distribucionPorTipo ?? [];
    if (!canvas || dist.length === 0) return;

    this.allocationChart?.destroy();
    this.allocationChart = new Chart(canvas, {
      type: 'doughnut',
      data: {
        labels: dist.map((d) => `${d.etiqueta} (${d.porcentaje}%)`),
        datasets: [
          {
            data: dist.map((d) => d.valorActualClp),
            backgroundColor: ['#3b82f6', '#10b981', '#f59e0b', '#8b5cf6'],
            borderColor: '#0f172a',
            borderWidth: 2
          }
        ]
      },
      options: {
        responsive: true,
        maintainAspectRatio: false,
        cutout: '64%',
        plugins: {
          legend: {
            position: 'bottom',
            labels: { color: '#cbd5e1', padding: 14, font: { size: 11 } }
          }
        }
      }
    });
  }

  private renderRankingChart(): void {
    const canvas = this.rankingCanvas?.nativeElement;
    const top = this.rankingGlobal().slice(0, 8);
    if (!canvas || top.length === 0) return;

    this.rankingChart?.destroy();
    this.rankingChart = new Chart(canvas, {
      type: 'bar',
      data: {
        labels: top.map((t) => t.simbolo),
        datasets: [
          {
            label: 'Rentabilidad Real vs UF (%)',
            data: top.map((t) => t.rentabilidadRealVsUfPct),
            backgroundColor: top.map((t) =>
              t.rentabilidadRealVsUfPct >= 0 ? 'rgba(16, 185, 129, 0.78)' : 'rgba(239, 68, 68, 0.75)'
            ),
            borderRadius: 6
          }
        ]
      },
      options: {
        responsive: true,
        maintainAspectRatio: false,
        plugins: {
          legend: {
            labels: { color: '#cbd5e1', font: { size: 11 } }
          }
        },
        scales: {
          x: {
            ticks: { color: '#cbd5e1', font: { size: 11 } },
            grid: { display: false }
          },
          y: {
            ticks: { color: '#94a3b8', callback: (v) => `${v}%` },
            grid: { color: 'rgba(148, 163, 184, 0.1)' }
          }
        }
      }
    });
  }
}
