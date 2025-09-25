import { Routes } from '@angular/router';
import { provideZoneChangeDetection } from '@angular/core';

export const routes: Routes = [
  {
    path: '',
    loadComponent: () => import('./pages/home/home.page').then(m => m.HomePage)
  },
  {
    path: 'about',
    loadComponent: () => import('./pages/about/about.page').then(m => m.AboutPage)
  },
  {
    path: 'expertise',
    loadComponent: () => import('./pages/expertise/expertise.page').then(m => m.ExpertisePage)
  },
  {
    path: 'projects',
    loadComponent: () => import('./pages/projects/projects.page').then(m => m.ProjectsPage)
  },
  {
    path: 'projects/:slug',
    loadComponent: () => import('./pages/project-detail/project-detail.page').then(m => m.ProjectDetailPage)
  },
  {
    path: 'talks',
    loadComponent: () => import('./pages/talks/talks.page').then(m => m.TalksPage)
  },
  {
    path: 'testimonials',
    loadComponent: () => import('./pages/testimonials/testimonials.page').then(m => m.TestimonialsPage)
  },
  {
    path: 'blog',
    loadComponent: () => import('./pages/blog/blog.page').then(m => m.BlogPage)
  },
  {
    path: 'blog/:slug',
    loadComponent: () => import('./pages/blog-detail/blog-detail.page').then(m => m.BlogDetailPage)
  },
  {
    path: 'contact',
    loadComponent: () => import('./pages/contact/contact.page').then(m => m.ContactPage)
  },
  {
    path: 'privacy',
    loadComponent: () => import('./pages/privacy/privacy.page').then(m => m.PrivacyPage)
  },
  {
    path: 'admin',
    loadChildren: () => import('./pages/admin/admin.routes').then(m => m.ADMIN_ROUTES)
  },
  {
    path: '**',
    redirectTo: ''
  }
];

export const appProviders = [provideZoneChangeDetection({ eventCoalescing: true })];
