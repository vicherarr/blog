import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ApiService, PagedResult, Post } from '../../services/api.service';
import { RouterModule } from '@angular/router';

@Component({
  standalone: true,
  selector: 'app-blog-page',
  imports: [CommonModule, RouterModule],
  templateUrl: './blog.page.html'
})
export class BlogPage implements OnInit {
  private readonly api = inject(ApiService);
  readonly posts = signal<Post[]>([]);

  ngOnInit(): void {
    this.api.getPosts().subscribe((res: PagedResult<Post>) => this.posts.set(res.items));
  }
}
