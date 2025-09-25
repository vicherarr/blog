import { Routes } from '@angular/router';

export const ADMIN_ROUTES: Routes = [
  {
    path: '',
    loadComponent: () => import('./dashboard.page').then(m => m.AdminDashboardPage)
  },
  {
    path: 'editor',
    loadComponent: () => import('./editor.page').then(m => m.AdminEditorPage)
  }
];
