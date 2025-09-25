import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute } from '@angular/router';
import { ApiService, Post } from '../../services/api.service';
import { ShareButtonsComponent } from '../../components/share-buttons/share-buttons.component';

@Component({
  standalone: true,
  selector: 'app-blog-detail-page',
  imports: [CommonModule, ShareButtonsComponent],
  templateUrl: './blog-detail.page.html'
})
export class BlogDetailPage implements OnInit {
  private readonly api = inject(ApiService);
  private readonly route = inject(ActivatedRoute);
  readonly post = signal<Post | null>(null);

  ngOnInit(): void {
    const slug = this.route.snapshot.paramMap.get('slug')!;
    this.api.getPost(slug).subscribe(res => this.post.set(res));
  }
}
