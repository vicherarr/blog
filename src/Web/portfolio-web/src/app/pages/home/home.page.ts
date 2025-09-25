import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HeroComponent } from '../../components/hero/hero.component';
import { ApiService, Project, Testimonial } from '../../services/api.service';
import { MetricCardComponent } from '../../components/metric-card/metric-card.component';
import { ProjectCardComponent } from '../../components/project-card/project-card.component';
import { TestimonialCardComponent } from '../../components/testimonial-card/testimonial-card.component';
import { KpiStripComponent } from '../../components/kpi-strip/kpi-strip.component';

@Component({
  standalone: true,
  selector: 'app-home-page',
  imports: [CommonModule, HeroComponent, MetricCardComponent, ProjectCardComponent, TestimonialCardComponent, KpiStripComponent],
  templateUrl: './home.page.html',
  styleUrls: ['./home.page.scss']
})
export class HomePage implements OnInit {
  private readonly api = inject(ApiService);

  readonly projects = signal<Project[]>([]);
  readonly testimonials = signal<Testimonial[]>([]);

  readonly highlights = [
    { value: '5+ años', label: 'Experiencia' },
    { value: '99.95%', label: 'SLO uptime' },
    { value: '850 RPS', label: 'Tráfico p95' },
    { value: '25+', label: 'Charlas & talleres' }
  ];

  ngOnInit(): void {
    this.api.getFeaturedProjects().subscribe(res => this.projects.set(res));
    this.api.getTestimonials().subscribe(res => this.testimonials.set(res));
  }
}
