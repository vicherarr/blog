import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-kpi-strip',
  standalone: true,
  imports: [CommonModule],
  template: `
    <dl class="grid gap-6 md:grid-cols-4">
      <div *ngFor="let kpi of kpis" class="card p-4 text-center">
        <dt class="text-xs uppercase tracking-widest text-slate-500">{{ kpi.label }}</dt>
        <dd class="text-3xl font-serif text-brand">{{ kpi.value }}</dd>
      </div>
    </dl>
  `
})
export class KpiStripComponent {
  @Input() kpis: { label: string; value: string }[] = [];
}
