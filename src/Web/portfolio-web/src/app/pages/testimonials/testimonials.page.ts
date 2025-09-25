import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ApiService, Testimonial } from '../../services/api.service';
import { TestimonialCardComponent } from '../../components/testimonial-card/testimonial-card.component';

@Component({
  standalone: true,
  selector: 'app-testimonials-page',
  imports: [CommonModule, TestimonialCardComponent],
  templateUrl: './testimonials.page.html'
})
export class TestimonialsPage implements OnInit {
  private readonly api = inject(ApiService);
  readonly testimonials = signal<Testimonial[]>([]);

  ngOnInit(): void {
    this.api.getTestimonials().subscribe(res => this.testimonials.set(res));
  }
}
