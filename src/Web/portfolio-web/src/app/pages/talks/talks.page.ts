import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ApiService, Talk } from '../../services/api.service';

@Component({
  standalone: true,
  selector: 'app-talks-page',
  imports: [CommonModule],
  templateUrl: './talks.page.html'
})
export class TalksPage implements OnInit {
  private readonly api = inject(ApiService);
  readonly talks = signal<Talk[]>([]);

  ngOnInit(): void {
    this.api.getTalks().subscribe(res => this.talks.set(res));
  }
}
