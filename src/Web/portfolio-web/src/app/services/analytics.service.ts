import { Injectable } from '@angular/core';

@Injectable({ providedIn: 'root' })
export class AnalyticsService {
  track(event: string, data?: Record<string, unknown>): void {
    if (typeof window === 'undefined') {
      return;
    }
    console.debug('[analytics]', event, data);
  }
}
