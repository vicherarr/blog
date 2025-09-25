import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  standalone: true,
  selector: 'app-admin-editor',
  imports: [CommonModule],
  template: `
    <section class="max-w-3xl mx-auto px-6 py-16 space-y-4">
      <h1 class="section-title">Editor Markdown</h1>
      <p class="text-slate-600 dark:text-slate-300">Borradores con autosave cada 30s, previsualización en vivo y programación de publicación.</p>
      <div class="card p-6">
        <p>El editor real se conecta a la API protegida (JWT/cookies) para guardar contenido y generar previews temporales.</p>
      </div>
    </section>
  `
})
export class AdminEditorPage {}
