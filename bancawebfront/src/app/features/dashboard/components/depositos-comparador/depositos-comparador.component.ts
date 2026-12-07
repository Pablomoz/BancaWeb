import { CommonModule } from '@angular/common';
import { Component, ElementRef, ViewChild, computed, inject, input, signal } from '@angular/core';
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
          <h2>Ahorro y Depósitos a Plazo vs. UF ({{ itemsFiltrados().length }} opciones · {{ cantidadBancos() }} bancos)</h2>
          <p class="subtitle">Compara Cuentas de Ahorro en UF y Depósitos a Plazo de los principales bancos de Chile frente a UF y TPM.</p>
        </div>
        <div class="header-badges">
          <button
            type="button"
            class="chip-quick"
            [class.active]="filtroBanco().toLowerCase() === 'bancoestado'"
            (click)="toggleBancoEstado()"
          >
            {{ filtroBanco().toLowerCase() === 'bancoestado' ? '✓ Viendo BancoEstado' : 'Ver solo BancoEstado' }}
          </button>
          <span class="chip-info">UF anual ref: {{ variacionUfAnual() | number:'1.2-2' }}%</span>
        </div>
      </div>

      <!-- Simulador Interactivo vs UF (visible arriba para respuesta inmediata al presionar Simular) -->
      <div #simulatorBox class="simulator-box" [class.sim-active]="resultadoSimulacion() !== null">
        <div class="sim-top">
          <h3>
            Simulador Rápido: Ahorro / Depósito vs. Inflación (UF)
            @if (bancoSeleccionado()) {
              <span class="sim-bank-tag">{{ bancoSeleccionado() }}</span>
            }
          </h3>
          @if (resultadoSimulacion()) {
            <button type="button" class="btn-clear" (click)="limpiarSimulacion()">Limpiar</button>
          }
        </div>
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

        @if (errorSimulacion(); as errMsg) {
          <div class="sim-error">{{ errMsg }}</div>
        }

        @if (resultadoSimulacion(); as sim) {
          <div class="sim-result" [class.positive]="sim.convieneFrenteAUf" [class.negative]="!sim.convieneFrenteAUf">
            <div class="sim-metrics">
              <div>
                <span class="m-label">Monto Inicial</span>
                <strong>\${{ sim.montoInicialClp | number:'1.0-0' }}</strong>
              </div>
              <div>
                <span class="m-label">Monto Final Nominal</span>
                <strong>\${{ sim.montoFinalNominalClp | number:'1.0-0' }}</strong>
              </div>
              <div>
                <span class="m-label">Interés Nominal</span>
                <strong class="pos">+\${{ sim.interesGanadoNominalClp | number:'1.0-0' }}</strong>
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

      <!-- Filtros por Producto, Banco, Moneda y Plazo -->
      <div class="filters-bar">
        <select class="filter-control" [ngModel]="filtroProducto()" (ngModelChange)="filtroProducto.set($event)">
          <option value="TODOS">Producto: Todos (Ahorro + DAP)</option>
          <option value="CUENTA_AHORRO">Solo Cuentas de Ahorro</option>
          <option value="DEPOSITO_PLAZO">Solo Depósitos a Plazo</option>
        </select>
        <input
          type="search"
          class="filter-control"
          placeholder="Buscar banco (ej. BancoEstado, Consorcio, Falabella, BCI...)"
          [ngModel]="filtroBanco()"
          (ngModelChange)="filtroBanco.set($event)"
        />
        <select class="filter-control" [ngModel]="filtroMoneda()" (ngModelChange)="filtroMoneda.set($event)">
          <option value="TODAS">Moneda: Todas</option>
          <option value="UF">Solo UF + Interés</option>
          <option value="CLP">Solo CLP (Pesos)</option>
        </select>
        <select class="filter-control" [ngModel]="filtroPlazo()" (ngModelChange)="filtroPlazo.set($event)">
          <option value="TODOS">Plazo: Todos</option>
          <option value="30">30 días</option>
          <option value="90">90 días</option>
          <option value="180">180 días</option>
          <option value="360">360 / 365 días</option>
        </select>
      </div>

      <div class="table-wrapper table-scroll">
        <table class="data-table">
          <thead>
            <tr>
              <th>Institución / Producto</th>
              <th>Tipo</th>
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
            @for (item of itemsFiltrados(); track item.instrumentoId) {
              <tr [class.selected-row]="selectedInstrumentoId() === item.instrumentoId">
                <td>
                  <div class="primary-cell">{{ item.banco }}</div>
                  <div class="secondary-cell">{{ item.nombre }}</div>
                </td>
                <td>
                  <span class="badge-prod" [class.ahorro]="item.tipoInstrumento === 'CUENTA_AHORRO'">
                    {{ item.tipoInstrumento === 'CUENTA_AHORRO' ? 'Ahorro' : 'DAP' }}
                  </span>
                </td>
                <td><span class="badge-moneda" [class.uf]="item.moneda === 'UF'">{{ item.moneda }}</span></td>
                <td class="num">{{ item.plazoDias }} días</td>
                <td class="num strong">
                  {{ item.moneda === 'UF' ? 'UF + ' : '' }}{{ item.tasaNominalAnual | number:'1.2-2' }}%
                </td>
                <td class="num">{{ item.tasaMensualEquivalente | number:'1.3-3' }}%</td>
                <td class="num" [class.pos]="item.spreadSobreTpm >= 0" [class.neg]="item.spreadSobreTpm < 0">
                  {{ item.spreadSobreTpm >= 0 ? '+' : '' }}{{ item.spreadSobreTpm | number:'1.2-2' }}%
                </td>
                <td class="num strong" [class.pos]="item.rentabilidadRealVsUf > 0" [class.neg]="item.rentabilidadRealVsUf <= 0">
                  {{ item.rentabilidadRealVsUf >= 0 ? '+' : '' }}{{ item.rentabilidadRealVsUf | number:'1.2-2' }}%
                </td>
                <td>
                  <span class="pill" [class.pill-ok]="item.superaInflacionUf" [class.pill-warn]="!item.superaInflacionUf">
                    {{ item.superaInflacionUf ? 'Supera UF' : 'Bajo UF' }}
                  </span>
                </td>
                <td>
                  <button
                    type="button"
                    class="btn-sim-row"
                    [class.active]="selectedInstrumentoId() === item.instrumentoId"
                    (click)="cargarEnSimulador(item)"
                  >
                    {{ selectedInstrumentoId() === item.instrumentoId ? 'Simulado ✓' : 'Simular' }}
                  </button>
                </td>
              </tr>
            }
          </tbody>
        </table>
      </div>
    </div>
  `,
  styles: [`
    .header-badges {
      display: flex;
      align-items: center;
      gap: 0.55rem;
      flex-wrap: wrap;
    }
    .chip-quick {
      background: rgba(245, 158, 11, 0.16);
      color: #fbbf24;
      border: 1px solid rgba(245, 158, 11, 0.4);
      border-radius: 999px;
      padding: 0.28rem 0.75rem;
      font-size: 0.76rem;
      font-weight: 700;
      cursor: pointer;
    }
    .chip-quick.active {
      background: #f59e0b;
      color: #0b1120;
    }
    .filters-bar {
      display: grid;
      grid-template-columns: 1.3fr 1.8fr 1fr 1fr;
      gap: 0.65rem;
      margin-bottom: 0.9rem;
    }
    @media (max-width: 900px) {
      .filters-bar { grid-template-columns: 1fr 1fr; }
    }
    @media (max-width: 560px) {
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
    .selected-row {
      background: rgba(59, 130, 246, 0.14) !important;
    }
    .badge-prod {
      padding: 0.15rem 0.48rem;
      border-radius: 6px;
      font-size: 0.7rem;
      font-weight: 700;
      background: rgba(99, 102, 241, 0.2);
      color: #a5b4fc;
    }
    .badge-prod.ahorro {
      background: rgba(16, 185, 129, 0.2);
      color: #34d399;
    }
    .btn-sim-row {
      background: rgba(59, 130, 246, 0.16);
      color: #93c5fd;
      border: 1px solid rgba(59, 130, 246, 0.35);
      border-radius: 6px;
      padding: 0.25rem 0.6rem;
      font-size: 0.74rem;
      font-weight: 600;
      cursor: pointer;
      white-space: nowrap;
    }
    .btn-sim-row:hover, .btn-sim-row.active {
      background: #2563eb;
      border-color: #3b82f6;
      color: #fff;
    }
    .simulator-box {
      margin-bottom: 1.25rem;
      padding: 1.1rem;
      border-radius: 12px;
      background: rgba(15, 23, 42, 0.65);
      border: 1px solid var(--border-subtle);
      transition: border-color 0.2s ease, box-shadow 0.2s ease;
    }
    .simulator-box.sim-active {
      border-color: rgba(59, 130, 246, 0.55);
      box-shadow: 0 0 0 1px rgba(59, 130, 246, 0.25);
    }
    .sim-top {
      display: flex;
      justify-content: space-between;
      align-items: center;
      gap: 0.5rem;
      margin-bottom: 0.85rem;
    }
    .simulator-box h3 {
      margin: 0;
      font-size: 0.95rem;
      color: var(--text-primary);
      display: flex;
      align-items: center;
      gap: 0.6rem;
      flex-wrap: wrap;
    }
    .btn-clear {
      background: transparent;
      border: 1px solid var(--border-subtle);
      color: var(--text-muted);
      border-radius: 6px;
      padding: 0.2rem 0.55rem;
      font-size: 0.74rem;
      cursor: pointer;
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
    .sim-error {
      margin-top: 0.75rem;
      padding: 0.65rem 0.85rem;
      border-radius: 8px;
      background: rgba(239, 68, 68, 0.15);
      border: 1px solid rgba(239, 68, 68, 0.4);
      color: #fecaca;
      font-size: 0.82rem;
    }
    .sim-result {
      margin-top: 1rem;
      padding: 0.95rem;
      border-radius: 10px;
      border: 1px solid var(--border-subtle);
    }
    .sim-result.positive { background: rgba(16, 185, 129, 0.12); border-color: rgba(16, 185, 129, 0.45); }
    .sim-result.negative { background: rgba(239, 68, 68, 0.12); border-color: rgba(239, 68, 68, 0.45); }
    .sim-metrics {
      display: grid;
      grid-template-columns: repeat(auto-fit, minmax(140px, 1fr));
      gap: 0.75rem;
      margin-bottom: 0.65rem;
    }
    .sim-metrics div { display: flex; flex-direction: column; gap: 0.2rem; }
    .m-label { font-size: 0.72rem; color: var(--text-muted); text-transform: uppercase; }
    .veredicto { margin: 0; font-size: 0.85rem; color: var(--text-primary); font-weight: 500; }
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
  @ViewChild('simulatorBox') simulatorBox?: ElementRef<HTMLDivElement>;

  private readonly analisisService = inject(AnalisisService);

  readonly depositos = input<DepositoPlazoComparativaDto[]>([]);
  readonly cuentasAhorro = input<DepositoPlazoComparativaDto[]>([]);
  readonly variacionUfAnual = input<number>(4.25);

  readonly filtroProducto = signal<'TODOS' | 'DEPOSITO_PLAZO' | 'CUENTA_AHORRO'>('TODOS');
  readonly filtroBanco = signal('');
  readonly filtroMoneda = signal<'TODAS' | 'CLP' | 'UF'>('TODAS');
  readonly filtroPlazo = signal<string>('TODOS');
  readonly bancoSeleccionado = signal<string | null>(null);
  readonly selectedInstrumentoId = signal<number | null>(null);
  readonly errorSimulacion = signal<string | null>(null);

  readonly todosLosProductos = computed(() => [...this.cuentasAhorro(), ...this.depositos()]);

  readonly cantidadBancos = computed(() => new Set(this.todosLosProductos().map((d) => d.banco)).size);

  readonly itemsFiltrados = computed(() => {
    const prod = this.filtroProducto();
    const q = this.filtroBanco().trim().toLowerCase();
    const mon = this.filtroMoneda();
    const plazo = this.filtroPlazo();

    return this.todosLosProductos()
      .filter((d) => {
        if (prod !== 'TODOS' && d.tipoInstrumento !== prod) return false;
        if (q && !d.banco.toLowerCase().includes(q) && !d.nombre.toLowerCase().includes(q)) return false;
        if (mon !== 'TODAS' && d.moneda !== mon) return false;
        if (plazo !== 'TODOS') {
          const p = Number(plazo);
          if (p === 360 ? d.plazoDias < 360 : d.plazoDias !== p) return false;
        }
        return true;
      })
      .sort((a, b) => b.rentabilidadRealVsUf - a.rentabilidadRealVsUf);
  });

  montoClp = 5000000;
  plazoDias = 90;
  tasaNominalAnualPct = 5.4;
  ufProyectadaPct = 4.25;

  readonly simulando = signal(false);
  readonly resultadoSimulacion = signal<SimularDepositoResponse | null>(null);

  toggleBancoEstado(): void {
    if (this.filtroBanco().toLowerCase() === 'bancoestado') {
      this.filtroBanco.set('');
    } else {
      this.filtroBanco.set('BancoEstado');
    }
  }

  limpiarSimulacion(): void {
    this.resultadoSimulacion.set(null);
    this.bancoSeleccionado.set(null);
    this.selectedInstrumentoId.set(null);
    this.errorSimulacion.set(null);
  }

  cargarEnSimulador(dep: DepositoPlazoComparativaDto): void {
    this.selectedInstrumentoId.set(dep.instrumentoId);
    this.bancoSeleccionado.set(`${dep.banco} — ${dep.nombre}`);
    this.plazoDias = dep.plazoDias;
    this.ufProyectadaPct = dep.variacionUfAnual;
    this.tasaNominalAnualPct =
      dep.moneda === 'UF'
        ? Number((dep.tasaNominalAnual + dep.variacionUfAnual).toFixed(2))
        : dep.tasaNominalAnual;
    this.simular();
    this.simulatorBox?.nativeElement.scrollIntoView({ behavior: 'smooth', block: 'center' });
  }

  simular(): void {
    this.simulando.set(true);
    this.errorSimulacion.set(null);
    this.analisisService
      .simularDepositoVsUf({
        montoClp: Number(this.montoClp),
        plazoDias: Number(this.plazoDias),
        tasaNominalAnualPct: Number(this.tasaNominalAnualPct),
        variacionUfAnualProyectadaPct: Number(this.ufProyectadaPct)
      })
      .subscribe({
        next: (res) => {
          this.resultadoSimulacion.set(res);
          this.simulando.set(false);
        },
        error: (err) => {
          this.errorSimulacion.set(err?.error?.mensaje ?? 'Error al simular. Verifica que el monto y plazo sean válidos.');
          this.simulando.set(false);
        }
      });
  }
}
