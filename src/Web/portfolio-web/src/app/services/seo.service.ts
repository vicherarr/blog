import { DOCUMENT } from '@angular/common';
import { Inject, Injectable } from '@angular/core';

@Injectable({ providedIn: 'root' })
export class SeoService {
  constructor(@Inject(DOCUMENT) private document: Document) {}

  bootstrapDefaultTags(): void {
    this.setMeta('description', 'Backend .NET Developer con 5+ años diseñando soluciones móviles, KMP y Azure.');
    this.setMeta('og:title', 'Portfolio Backend .NET | Android | KMP');
    this.setMeta('og:description', 'Arquitecto de software especializado en APIs resilientes y experiencias móviles.');
    this.setMeta('og:type', 'website');
    this.setMeta('og:url', 'https://miportafolio.dev');
    this.setMeta('twitter:card', 'summary_large_image');
    this.appendJsonLd({
      '@context': 'https://schema.org',
      '@type': 'Person',
      name: 'Jhon Doe',
      jobTitle: 'Backend .NET Developer',
      url: 'https://miportafolio.dev',
      sameAs: ['https://linkedin.com/in/jhondoe', 'https://github.com/jhondoe']
    });
  }

  setMeta(name: string, content: string): void {
    let element = this.document.querySelector(`meta[name='${name}']`) as HTMLMetaElement | null;
    if (!element) {
      element = this.document.createElement('meta');
      element.setAttribute('name', name);
      this.document.head.appendChild(element);
    }
    element.setAttribute('content', content);
  }

  appendJsonLd(schema: Record<string, unknown>): void {
    const script = this.document.createElement('script');
    script.type = 'application/ld+json';
    script.text = JSON.stringify(schema);
    this.document.head.appendChild(script);
  }
}
