import { Component, inject, signal } from '@angular/core';
import { RouterModule, RouterOutlet } from '@angular/router';
import { ThemeService } from './services/theme.service';
import { SeoService } from './services/seo.service';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [RouterOutlet, RouterModule],
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.scss']
})
export class AppComponent {
  private readonly theme = inject(ThemeService);
  private readonly seo = inject(SeoService);
  readonly prefersDark = signal(this.theme.isDarkMode());

  constructor() {
    this.seo.bootstrapDefaultTags();
    this.theme.applyTheme(this.prefersDark());
  }

  toggleTheme(): void {
    const newValue = !this.prefersDark();
    this.prefersDark.set(newValue);
    this.theme.applyTheme(newValue);
  }
}
