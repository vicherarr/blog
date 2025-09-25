import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-share-buttons',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="flex gap-3">
      <a class="btn-secondary" [href]="`https://www.linkedin.com/shareArticle?url=${url}`" target="_blank" rel="noopener">LinkedIn</a>
      <a class="btn-secondary" [href]="`https://twitter.com/intent/tweet?url=${url}&text=${text}`" target="_blank" rel="noopener">X</a>
    </div>
  `
})
export class ShareButtonsComponent {
  @Input() url = '';
  @Input() text = '';
}
