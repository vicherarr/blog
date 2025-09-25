import { Injectable } from '@angular/core';

@Injectable({ providedIn: 'root' })
export class ThemeService {
  private storageKey = 'portfolio-theme';

  isDarkMode(): boolean {
    const stored = typeof window !== 'undefined' ? localStorage.getItem(this.storageKey) : null;
    if (stored) {
      return stored === 'dark';
    }
    return typeof window !== 'undefined' ? window.matchMedia('(prefers-color-scheme: dark)').matches : false;
  }

  applyTheme(dark: boolean): void {
    if (typeof document === 'undefined') {
      return;
    }
    const root = document.documentElement;
    root.dataset['theme'] = dark ? 'dark' : 'light';
    localStorage.setItem(this.storageKey, dark ? 'dark' : 'light');
  }
}
