import { Component, Input } from '@angular/core';
import { CommonModule, NgOptimizedImage } from '@angular/common';

@Component({
  selector: 'app-project-gallery',
  standalone: true,
  imports: [CommonModule, NgOptimizedImage],
  template: `
    <div class="grid gap-4 md:grid-cols-3">
      <figure *ngFor="let image of images" class="overflow-hidden rounded-xl">
        <img [ngSrc]="image" width="480" height="320" alt="Captura de proyecto" class="w-full h-full object-cover" loading="lazy" />
      </figure>
    </div>
  `
})
export class ProjectGalleryComponent {
  @Input() images: string[] = [];
}
