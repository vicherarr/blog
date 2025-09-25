import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-metric-card',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="card p-6 text-center" role="group" aria-label="{{ label }}">
      <div class="text-4xl font-serif text-brand">{{ value }}</div>
      <div class="mt-2 text-sm uppercase tracking-widest text-slate-500 dark:text-slate-400">{{ label }}</div>
    </div>
  `
})
export class MetricCardComponent {
  @Input() value = '';
  @Input() label = '';
}
