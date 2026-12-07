import { CommonModule } from '@angular/common';
import { Component, computed, input, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { FondoMutuoRankingDto } from '../../../../core/models';

@Component({
  selector: 'app-fondos-ranking',
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
    <div class="panel-card">
      <div class="panel-header">
        <div>
          <h2>Ranking de Fondos Mutuos (CMF / BuscaFondos)</h2>
          <p class="subtitle">Comparativa por rentabilidad neta de TAC (Tasa Anual de Costos) y retorno real frente a la UF.</p>
        </div>
        <div class="filters-row">
          <button
            type="button"
            class="chip-quick"
            [class.active]="filtroTexto().toLowerCase() === 'bancoestado'"
            (click)="filtroTexto.set(filtroTexto().toLowerCase() === 'bancoestado' ? '' : 'BancoEstado')"
          >
            {{ filtroTexto().toLowerCase() === 'bancoestado' ? '✓ BancoEstado AGF' : 'Ver BancoEstado AGF' }}
          </button>
          <input
            type="search"
            class="search-input"
            placeholder="Filtrar por fondo o AGF..."
            [ngModel]="filtroTexto()"
            (ngModelChange)="filtroTexto.set($event)"
          />
          <select class="select-input" [ngModel]="orden()" (ngModelChange)="orden.set($event)">
            <option value="score">Orden: Score Eficiencia</option>
            <option value="real">Orden: Real vs UF</option>
            <option value="tac">Orden: Menor TAC</option>
          </select>
        </div>
      </div>

      <div class="table-wrapper">
        <table class="data-table">
          <thead>
            <tr>
              <th>#</th>
              <th>Fondo Mutuo / AGF</th>
              <th>Serie</th>
              <th>Categoría</th>
              <th class="num">Valor Cuota</th>
              <th class="num">TAC Anual</th>
              <th class="num">Rent. 30D</th>
              <th class="num">Neta TAC</th>
              <th class="num">Real vs UF</th>
              <th class="num">Score</th>
            </tr>
          </thead>
          <tbody>
            @for (fm of fondosFiltrados(); track fm.instrumentoId) {
              <tr>
                <td>
                  <span class="rank-badge" [class.top1]="fm.ranking === 1">#{{ fm.ranking }}</span>
                </td>
                <td>
                  <div class="primary-cell">{{ fm.nombre }}</div>
                  <div class="secondary-cell">{{ fm.administradora }} · {{ fm.simbolo }}</div>
                </td>
                <td><span class="chip-serie">{{ fm.serie }}</span></td>
                <td>{{ fm.categoria }}</td>
                <td class="num">{{ fm.moneda }} {{ fm.valorCuotaActual | number:'1.2-2' }}</td>
                <td class="num">
                  <span [class.tac-low]="fm.tacAnualPct <= 1.0" [class.tac-high]="fm.tacAnualPct > 1.5">
                    {{ fm.tacAnualPct | number:'1.2-2' }}%
                  </span>
                </td>
                <td class="num" [class.pos]="fm.rentabilidad30DiasPct >= 0" [class.neg]="fm.rentabilidad30DiasPct < 0">
                  {{ fm.rentabilidad30DiasPct >= 0 ? '+' : '' }}{{ fm.rentabilidad30DiasPct | number:'1.2-2' }}%
                </td>
                <td class="num" [class.pos]="fm.rentabilidadNetaTacPct >= 0" [class.neg]="fm.rentabilidadNetaTacPct < 0">
                  {{ fm.rentabilidadNetaTacPct >= 0 ? '+' : '' }}{{ fm.rentabilidadNetaTacPct | number:'1.2-2' }}%
                </td>
                <td class="num strong" [class.pos]="fm.rentabilidadRealVsUfPct >= 0" [class.neg]="fm.rentabilidadRealVsUfPct < 0">
                  {{ fm.rentabilidadRealVsUfPct >= 0 ? '+' : '' }}{{ fm.rentabilidadRealVsUfPct | number:'1.2-2' }}%
                </td>
                <td class="num strong">{{ fm.scoreEficiencia | number:'1.2-2' }}</td>
              </tr>
            }
          </tbody>
        </table>
      </div>
    </div>
  `,
  styles: [`
    .filters-row {
      display: flex;
      gap: 0.6rem;
      flex-wrap: wrap;
      align-items: center;
    }
    .chip-quick {
      background: rgba(245, 158, 11, 0.16);
      color: #fbbf24;
      border: 1px solid rgba(245, 158, 11, 0.4);
      border-radius: 999px;
      padding: 0.35rem 0.75rem;
      font-size: 0.76rem;
      font-weight: 700;
      cursor: pointer;
    }
    .chip-quick.active {
      background: #f59e0b;
      color: #0b1120;
    }
    .search-input, .select-input {
      background: var(--bg-input);
      border: 1px solid var(--border-subtle);
      color: var(--text-primary);
      border-radius: 8px;
      padding: 0.45rem 0.7rem;
      font-size: 0.82rem;
    }
    .rank-badge {
      display: inline-flex;
      align-items: center;
      justify-content: center;
      width: 28px;
      height: 28px;
      border-radius: 8px;
      background: rgba(148, 163, 184, 0.16);
      font-weight: 700;
      font-size: 0.78rem;
    }
    .rank-badge.top1 {
      background: rgba(245, 158, 11, 0.22);
      color: #fbbf24;
    }
    .chip-serie {
      background: rgba(99, 102, 241, 0.18);
      color: #a5b4fc;
      padding: 0.15rem 0.45rem;
      border-radius: 6px;
      font-size: 0.74rem;
      font-weight: 600;
    }
    .tac-low { color: #34d399; font-weight: 600; }
    .tac-high { color: #fbbf24; font-weight: 600; }
  `]
})
export class FondosRankingComponent {
  readonly fondos = input<FondoMutuoRankingDto[]>([]);
  readonly filtroTexto = signal('');
  readonly orden = signal<'score' | 'real' | 'tac'>('score');

  readonly fondosFiltrados = computed(() => {
    const q = this.filtroTexto().trim().toLowerCase();
    const list = this.fondos().filter((f) =>
      !q ||
      f.nombre.toLowerCase().includes(q) ||
      f.administradora.toLowerCase().includes(q) ||
      f.categoria.toLowerCase().includes(q)
    );

    const sortBy = this.orden();
    return [...list].sort((a, b) => {
      if (sortBy === 'real') return b.rentabilidadRealVsUfPct - a.rentabilidadRealVsUfPct;
      if (sortBy === 'tac') return a.tacAnualPct - b.tacAnualPct;
      return b.scoreEficiencia - a.scoreEficiencia;
    });
  });
}
