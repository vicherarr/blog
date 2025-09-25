import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ApiService, TimelineItem } from '../../services/api.service';
import { TimelineComponent } from '../../components/timeline/timeline.component';

@Component({
  standalone: true,
  selector: 'app-about-page',
  imports: [CommonModule, TimelineComponent],
  templateUrl: './about.page.html',
  styleUrls: ['./about.page.scss']
})
export class AboutPage implements OnInit {
  private readonly api = inject(ApiService);
  readonly timeline = signal<TimelineItem[]>([]);

  ngOnInit(): void {
    this.api.getTimeline().subscribe(res => this.timeline.set(res));
  }
}
