import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  standalone: true,
  selector: 'app-admin-dashboard',
  imports: [CommonModule],
  template: `
    <section class="max-w-4xl mx-auto px-6 py-16 space-y-6">
      <h1 class="section-title">Panel de administración</h1>
      <p class="text-slate-600 dark:text-slate-300">Gestiona proyectos, posts, charlas y testimonios. Acceso restringido a roles Owner/Editor.</p>
      <ul class="list-disc pl-5 text-sm space-y-2">
        <li>CRUD completo con estados (draft/published/scheduled)</li>
        <li>Autosave y vista previa segura</li>
        <li>Publicación simultánea a API + CDN</li>
      </ul>
    </section>
  `
})
export class AdminDashboardPage {}
