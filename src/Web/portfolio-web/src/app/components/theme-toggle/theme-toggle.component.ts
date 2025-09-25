import { Component, EventEmitter, Input, Output } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-theme-toggle',
  standalone: true,
  imports: [CommonModule],
  template: `
    <button type="button" (click)="toggle.emit()" class="rounded-full border border-slate-300 dark:border-slate-700 p-2" [attr.aria-pressed]="active">
      <span class="material-symbols-rounded">{{ active ? 'dark_mode' : 'light_mode' }}</span>
      <span class="sr-only">Cambiar tema</span>
    </button>
  `
})
export class ThemeToggleComponent {
  @Input() active = false;
  @Output() toggle = new EventEmitter<void>();
}
