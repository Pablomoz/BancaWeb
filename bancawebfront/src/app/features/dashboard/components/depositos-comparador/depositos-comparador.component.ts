import { CommonModule } from '@angular/common';
import { Component, computed, inject, input, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import {
  DepositoPlazoComparativaDto,
  SimularDepositoResponse
} from '../../../../core/models';
import { AnalisisService } from '../../../../core/services/analisis.service';

@Component({
  selector: 'app-depositos-comparador',
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
    <div class="panel-card">
      <div class="panel-header">
        <div>
          <h2>Comparador de Depósitos a Plazo vs. UF ({{ depositosFiltrados().length }} opciones · {{ cantidadBancos() }} bancos)</h2>
          <p class="subtitle">Análisis de rentabilidad real (ecuación de Fisher) y spread frente a la TPM del Banco Central. Haz clic en cualquier banco para simularlo.</p>
        </div>
        <span class="chip-info">UF anual ref: {{ variacionUfAnual() | number:'1.2-2' }}%</span>
      </div>

      <!-- Filtros por Banco, Moneda y Plazo -->
      <div class="filters-bar">
        <input
          type="search"
          class="filter-control"
          placeholder="Buscar banco (ej. Consorcio, Falabella, Coopeuch, BCI...)"
          [ngModel]="filtroBanco()"
          (ngModelChange)="filtroBanco.set($event)"
        />
        <select class="filter-control" [ngModel]="filtroMoneda()" (ngModelChange)="filtroMoneda.set($event)">
          <option value="TODAS">Moneda: Todas</option>
          <option value="CLP">Solo CLP (Pesos)</option>
          <option value="UF">Solo UF + Spread</option>
        </select>
        <select class="filter-control" [ngModel]="filtroPlazo()" (ngModelChange)="filtroPlazo.set($event)">
          <option value="TODOS">Plazo: Todos</option>
          <option value="30">30 días</option>
          <option value="90">90 días</option>
          <option value="180">180 días</option>
          <option value="360">360 días</option>
        </select>
      </div>

      <div class="table-wrapper table-scroll">
        <table class="data-table">
          <thead>
            <tr>
              <th>Institución / Producto</th>
              <th>Moneda</th>
              <th class="num">Plazo</th>
              <th class="num">Tasa Anual</th>
              <th class="num">Tasa Mensual</th>
              <th class="num">Spread vs TPM</th>
              <th class="num">Real vs UF</th>
              <th>Estado</th>
              <th></th>
            </tr>
          </thead>
          <tbody>
            @for (dep of depositosFiltrados(); track dep.instrumentoId) {
              <tr>
                <td>
                  <div class="primary-cell">{{ dep.banco }}</div>
                  <div class="secondary-cell">{{ dep.nombre }}</div>
                </td>
                <td><span class="badge-moneda" [class.uf]="dep.moneda === 'UF'">{{ dep.moneda }}</span></td>
                <td class="num">{{ dep.plazoDias }} días</td>
                <td class="num strong">
                  {{ dep.moneda === 'UF' ? 'UF + ' : '' }}{{ dep.tasaNominalAnual | number:'1.2-2' }}%
                </td>
                <td class="num">{{ dep.tasaMensualEquivalente | number:'1.3-3' }}%</td>
                <td class="num" [class.pos]="dep.spreadSobreTpm >= 0" [class.neg]="dep.spreadSobreTpm < 0">
                  {{ dep.spreadSobreTpm >= 0 ? '+' : '' }}{{ dep.spreadSobreTpm | number:'1.2-2' }}%
                </td>
                <td class="num strong" [class.pos]="dep.rentabilidadRealVsUf > 0" [class.neg]="dep.rentabilidadRealVsUf <= 0">
                  {{ dep.rentabilidadRealVsUf >= 0 ? '+' : '' }}{{ dep.rentabilidadRealVsUf | number:'1.2-2' }}%
                </td>
                <td>
                  <span class="pill" [class.pill-ok]="dep.superaInflacionUf" [class.pill-warn]="!dep.superaInflacionUf">
                    {{ dep.superaInflacionUf ? 'Supera UF' : 'Bajo UF' }}
                  </span>
                </td>
                <td>
                  <button type="button" class="btn-sim-row" (click)="cargarEnSimulador(dep)">Simular</button>
                </td>
              </tr>
            }
          </tbody>
        </table>
      </div>

      <!-- Simulador Interactivo DAP vs UF -->
      <div class="simulator-box">
        <h3>
          Simulador Rápido: Depósito vs. Inflación (UF)
          @if (bancoSeleccionado()) {
            <span class="sim-bank-tag">{{ bancoSeleccionado() }}</span>
          }
        </h3>
        <form class="sim-form" (ngSubmit)="simular()">
          <label>
            <span>Monto (CLP)</span>
            <input type="number" name="montoClp" [(ngModel)]="montoClp" min="10000" step="100000" required />
          </label>
          <label>
            <span>Plazo (Días)</span>
            <input type="number" name="plazoDias" [(ngModel)]="plazoDias" min="7" max="1080" required />
          </label>
          <label>
            <span>Tasa Nominal Anual (%)</span>
            <input type="number" name="tasaNominal" [(ngModel)]="tasaNominalAnualPct" min="0.1" max="30" step="0.05" required />
          </label>
          <label>
            <span>UF Anual Proy. (%)</span>
            <input type="number" name="ufProyectada" [(ngModel)]="ufProyectadaPct" min="0" max="20" step="0.1" />
          </label>
          <button type="submit" class="btn-primary" [disabled]="simulando()">
            {{ simulando() ? 'Calculando...' : 'Simular vs UF' }}
          </button>
        </form>

        @if (resultadoSimulacion(); as sim) {
          <div class="sim-result" [class.positive]="sim.convieneFrenteAUf" [class.negative]="!sim.convieneFrenteAUf">
            <div class="sim-metrics">
              <div>
                <span class="m-label">Monto Final Nominal</span>
                <strong>\${{ sim.montoFinalNominalClp | number:'1.0-0' }}</strong>
              </div>
              <div>
                <span class="m-label">Interés Nominal</span>
                <strong>+\${{ sim.interesGanadoNominalClp | number:'1.0-0' }}</strong>
              </div>
              <div>
                <span class="m-label">Erosión por UF</span>
                <strong class="neg">-\${{ sim.perdidaPoderAdquisitivoUfClp | number:'1.0-0' }}</strong>
              </div>
              <div>
                <span class="m-label">Ganancia Real Neta</span>
                <strong [class.pos]="sim.gananciaRealClp >= 0" [class.neg]="sim.gananciaRealClp < 0">
                  {{ sim.gananciaRealClp >= 0 ? '+' : '' }}\${{ sim.gananciaRealClp | number:'1.0-0' }}
                </strong>
              </div>
            </div>
            <p class="veredicto">{{ sim.veredicto }}</p>
          </div>
        }
      </div>
    </div>
  `,
  styles: [`
    .filters-bar {
      display: grid;
      grid-template-columns: 2fr 1fr 1fr;
      gap: 0.65rem;
      margin-bottom: 0.9rem;
    }
    @media (max-width: 720px) {
      .filters-bar { grid-template-columns: 1fr; }
    }
    .filter-control {
      background: var(--bg-input);
      border: 1px solid var(--border-subtle);
      color: var(--text-primary);
      border-radius: 8px;
      padding: 0.48rem 0.7rem;
      font-size: 0.82rem;
    }
    .table-scroll {
      max-height: 430px;
      overflow-y: auto;
    }
    .btn-sim-row {
      background: rgba(59, 130, 246, 0.16);
      color: #93c5fd;
      border: 1px solid rgba(59, 130, 246, 0.35);
      border-radius: 6px;
      padding: 0.25rem 0.55rem;
      font-size: 0.74rem;
      font-weight: 600;
      cursor: pointer;
    }
    .btn-sim-row:hover {
      background: rgba(59, 130, 246, 0.3);
      color: #fff;
    }
    .simulator-box {
      margin-top: 1.5rem;
      padding: 1.15rem;
      border-radius: 12px;
      background: rgba(15, 23, 42, 0.55);
      border: 1px solid var(--border-subtle);
    }
    .simulator-box h3 {
      margin: 0 0 0.9rem 0;
      font-size: 0.95rem;
      color: var(--text-primary);
      display: flex;
      align-items: center;
      gap: 0.6rem;
      flex-wrap: wrap;
    }
    .sim-bank-tag {
      font-size: 0.74rem;
      background: rgba(16, 185, 129, 0.18);
      color: #34d399;
      padding: 0.18rem 0.55rem;
      border-radius: 999px;
    }
    .sim-form {
      display: grid;
      grid-template-columns: repeat(auto-fit, minmax(150px, 1fr));
      gap: 0.75rem;
      align-items: end;
    }
    .sim-form label {
      display: flex;
      flex-direction: column;
      gap: 0.3rem;
      font-size: 0.76rem;
      color: var(--text-muted);
    }
    .sim-form input {
      background: var(--bg-input);
      border: 1px solid var(--border-subtle);
      border-radius: 8px;
      padding: 0.52rem 0.65rem;
      color: var(--text-primary);
      font-variant-numeric: tabular-nums;
    }
    .sim-result {
      margin-top: 1rem;
      padding: 0.95rem;
      border-radius: 10px;
      border: 1px solid var(--border-subtle);
    }
    .sim-result.positive { background: rgba(16, 185, 129, 0.1); border-color: rgba(16, 185, 129, 0.35); }
    .sim-result.negative { background: rgba(239, 68, 68, 0.1); border-color: rgba(239, 68, 68, 0.35); }
    .sim-metrics {
      display: grid;
      grid-template-columns: repeat(auto-fit, minmax(150px, 1fr));
      gap: 0.75rem;
      margin-bottom: 0.65rem;
    }
    .sim-metrics div { display: flex; flex-direction: column; gap: 0.2rem; }
    .m-label { font-size: 0.72rem; color: var(--text-muted); text-transform: uppercase; }
    .veredicto { margin: 0; font-size: 0.85rem; color: var(--text-primary); }
    .badge-moneda {
      padding: 0.16rem 0.48rem;
      border-radius: 6px;
      font-size: 0.72rem;
      font-weight: 700;
      background: rgba(148, 163, 184, 0.15);
      color: #cbd5e1;
    }
    .badge-moneda.uf { background: rgba(59, 130, 246, 0.22); color: #60a5fa; }
  `]
})
export class DepositosComparadorComponent {
  private readonly analisisService = inject(AnalisisService);

  readonly depositos = input<DepositoPlazoComparativaDto[]>([]);
  readonly variacionUfAnual = input<number>(4.25);

  readonly filtroBanco = signal('');
  readonly filtroMoneda = signal<'TODAS' | 'CLP' | 'UF'>('TODAS');
  readonly filtroPlazo = signal<string>('TODOS');
  readonly bancoSeleccionado = signal<string | null>(null);

  readonly cantidadBancos = computed(() => new Set(this.depositos().map((d) => d.banco)).size);

  readonly depositosFiltrados = computed(() => {
    const q = this.filtroBanco().trim().toLowerCase();
    const mon = this.filtroMoneda();
    const plazo = this.filtroPlazo();

    return this.depositos().filter((d) => {
      if (q && !d.banco.toLowerCase().includes(q) && !d.nombre.toLowerCase().includes(q)) return false;
      if (mon !== 'TODAS' && d.moneda !== mon) return false;
      if (plazo !== 'TODOS' && d.plazoDias !== Number(plazo)) return false;
      return true;
    });
  });

  montoClp = 5000000;
  plazoDias = 90;
  tasaNominalAnualPct = 5.4;
  ufProyectadaPct = 4.25;

  readonly simulando = signal(false);
  readonly resultadoSimulacion = signal<SimularDepositoResponse | null>(null);

  cargarEnSimulador(dep: DepositoPlazoComparativaDto): void {
    this.bancoSeleccionado.set(`${dep.banco} (${dep.plazoDias}d ${dep.moneda})`);
    this.plazoDias = dep.plazoDias;
    this.ufProyectadaPct = dep.variacionUfAnual;
    this.tasaNominalAnualPct =
      dep.moneda === 'UF'
        ? Number((dep.tasaNominalAnual + dep.variacionUfAnual).toFixed(2))
        : dep.tasaNominalAnual;
    this.simular();
  }

  simular(): void {
    this.simulando.set(true);
    this.analisisService
      .simularDepositoVsUf({
        montoClp: this.montoClp,
        plazoDias: this.plazoDias,
        tasaNominalAnualPct: this.tasaNominalAnualPct,
        variacionUfAnualProyectadaPct: this.ufProyectadaPct
      })
      .subscribe({
        next: (res) => {
          this.resultadoSimulacion.set(res);
          this.simulando.set(false);
        },
        error: () => {
          this.simulando.set(false);
        }
      });
  }
}
