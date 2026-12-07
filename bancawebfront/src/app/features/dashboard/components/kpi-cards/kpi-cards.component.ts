import { CommonModule } from '@angular/common';
import { Component, input } from '@angular/core';
import { ResumenIndicadoresDto, ResumenPortafolioDto } from '../../../../core/models';

@Component({
  selector: 'app-kpi-cards',
  standalone: true,
  imports: [CommonModule],
  template: `
    <section class="kpi-grid">
      <!-- UF -->
      <article class="kpi-card">
        <div class="kpi-header">
          <span class="kpi-label">Unidad de Fomento (UF)</span>
          <span class="kpi-tag tag-uf">CHILE</span>
        </div>
        <div class="kpi-value">
          \${{ indicadores()?.uf?.valor ?? 0 | number:'1.2-2' }}
        </div>
        <div class="kpi-footer">
          <span class="badge-neutral">Var. anual est.: {{ indicadores()?.variacionUfAnualEstimada ?? 0 | number:'1.2-2' }}%</span>
          <span class="kpi-source">{{ indicadores()?.uf?.fuente ?? 'mindicador.cl' }}</span>
        </div>
      </article>

      <!-- TPM -->
      <article class="kpi-card">
        <div class="kpi-header">
          <span class="kpi-label">Tasa Política Monetaria (TPM)</span>
          <span class="kpi-tag tag-tpm">BCCH</span>
        </div>
        <div class="kpi-value">
          {{ indicadores()?.tpm?.valor ?? 0 | number:'1.2-2' }}%
        </div>
        <div class="kpi-footer">
          <span class="badge-neutral">Benchmark Renta Fija</span>
          <span class="kpi-source">Anual</span>
        </div>
      </article>

      <!-- Dólar Observado -->
      <article class="kpi-card">
        <div class="kpi-header">
          <span class="kpi-label">Dólar Observado (USD/CLP)</span>
          <span class="kpi-tag tag-usd">FX</span>
        </div>
        <div class="kpi-value">
          \${{ indicadores()?.dolar?.valor ?? 0 | number:'1.2-2' }}
        </div>
        <div class="kpi-footer">
          <span [class]="(indicadores()?.dolar?.variacionDiaria ?? 0) >= 0 ? 'delta-pos' : 'delta-neg'">
            {{ (indicadores()?.dolar?.variacionDiaria ?? 0) >= 0 ? '▲' : '▼' }}
            {{ indicadores()?.dolar?.variacionDiaria ?? 0 | number:'1.2-2' }}% diario
          </span>
          <span class="kpi-source">{{ indicadores()?.dolar?.fecha | date:'dd/MM' }}</span>
        </div>
      </article>

      <!-- Valor Total Portafolio -->
      <article class="kpi-card kpi-highlight">
        <div class="kpi-header">
          <span class="kpi-label">Patrimonio Consolidado</span>
          <span class="kpi-tag tag-port">{{ portafolio()?.cantidadPosiciones ?? 0 }} activos</span>
        </div>
        <div class="kpi-value">
          \${{ portafolio()?.valorActualTotalClp ?? 0 | number:'1.0-0' }} <small>CLP</small>
        </div>
        <div class="kpi-footer">
          <span [class]="(portafolio()?.gananciaPerdidaTotalClp ?? 0) >= 0 ? 'delta-pos' : 'delta-neg'">
            {{ (portafolio()?.gananciaPerdidaTotalClp ?? 0) >= 0 ? '+' : '' }}\${{ portafolio()?.gananciaPerdidaTotalClp ?? 0 | number:'1.0-0' }}
            ({{ portafolio()?.rentabilidadNominalTotalPct ?? 0 | number:'1.2-2' }}%)
          </span>
          <span [class]="(portafolio()?.rentabilidadRealVsUfPct ?? 0) >= 0 ? 'badge-real-pos' : 'badge-real-neg'">
            Real vs UF: {{ (portafolio()?.rentabilidadRealVsUfPct ?? 0) >= 0 ? '+' : '' }}{{ portafolio()?.rentabilidadRealVsUfPct ?? 0 | number:'1.2-2' }}%
          </span>
        </div>
      </article>
    </section>
  `,
  styles: [`
    .kpi-grid {
      display: grid;
      grid-template-columns: repeat(auto-fit, minmax(240px, 1fr));
      gap: 1rem;
      margin-bottom: 1.5rem;
    }
    .kpi-card {
      background: var(--bg-card);
      border: 1px solid var(--border-subtle);
      border-radius: 14px;
      padding: 1.25rem;
      display: flex;
      flex-direction: column;
      gap: 0.65rem;
      transition: transform 0.18s ease, border-color 0.18s ease;
    }
    .kpi-card:hover {
      transform: translateY(-2px);
      border-color: var(--accent-blue);
    }
    .kpi-highlight {
      background: linear-gradient(135deg, rgba(16, 185, 129, 0.12), rgba(59, 130, 246, 0.12));
      border-color: rgba(16, 185, 129, 0.35);
    }
    .kpi-header {
      display: flex;
      justify-content: space-between;
      align-items: center;
      gap: 0.5rem;
    }
    .kpi-label {
      font-size: 0.8rem;
      color: var(--text-muted);
      font-weight: 500;
      text-transform: uppercase;
      letter-spacing: 0.04em;
    }
    .kpi-tag {
      font-size: 0.68rem;
      font-weight: 700;
      padding: 0.18rem 0.5rem;
      border-radius: 999px;
    }
    .tag-uf { background: rgba(59, 130, 246, 0.18); color: #60a5fa; }
    .tag-tpm { background: rgba(245, 158, 11, 0.18); color: #fbbf24; }
    .tag-usd { background: rgba(16, 185, 129, 0.18); color: #34d399; }
    .tag-port { background: rgba(139, 92, 246, 0.22); color: #c4b5fd; }
    .kpi-value {
      font-size: 1.7rem;
      font-weight: 700;
      color: var(--text-primary);
      font-variant-numeric: tabular-nums;
      letter-spacing: -0.02em;
    }
    .kpi-value small {
      font-size: 0.82rem;
      font-weight: 500;
      color: var(--text-muted);
    }
    .kpi-footer {
      display: flex;
      justify-content: space-between;
      align-items: center;
      font-size: 0.78rem;
      flex-wrap: wrap;
      gap: 0.35rem;
    }
    .kpi-source, .badge-neutral { color: var(--text-muted); }
    .delta-pos { color: #34d399; font-weight: 600; }
    .delta-neg { color: #f87171; font-weight: 600; }
    .badge-real-pos {
      background: rgba(16, 185, 129, 0.18);
      color: #34d399;
      padding: 0.15rem 0.45rem;
      border-radius: 6px;
      font-weight: 600;
    }
    .badge-real-neg {
      background: rgba(239, 68, 68, 0.18);
      color: #f87171;
      padding: 0.15rem 0.45rem;
      border-radius: 6px;
      font-weight: 600;
    }
  `]
})
export class KpiCardsComponent {
  readonly indicadores = input<ResumenIndicadoresDto | null>(null);
  readonly portafolio = input<ResumenPortafolioDto | null>(null);
}
