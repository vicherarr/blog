import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Testimonial } from '../../services/api.service';

@Component({
  selector: 'app-testimonial-card',
  standalone: true,
  imports: [CommonModule],
  template: `
    <figure class="card p-6 flex flex-col gap-4">
      <div class="flex items-center gap-3">
        <img [src]="testimonial.avatarUrl" alt="Foto de {{ testimonial.authorName }}" class="w-12 h-12 rounded-full" />
        <div>
          <div class="font-semibold">{{ testimonial.authorName }}</div>
          <div class="text-xs text-slate-500">{{ testimonial.authorRole }}</div>
        </div>
      </div>
      <blockquote class="text-slate-600 dark:text-slate-300">“{{ testimonial.quote }}”</blockquote>
      <a *ngIf="testimonial.link" [href]="testimonial.link" rel="noopener" target="_blank" class="text-sm text-brand">Ver perfil</a>
    </figure>
  `
})
export class TestimonialCardComponent {
  @Input() testimonial!: Testimonial;
}
