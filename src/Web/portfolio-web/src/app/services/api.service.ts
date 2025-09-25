import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../environments/environment';
import { Observable } from 'rxjs';

export interface Project {
  id: string;
  slug: string;
  title: string;
  summary: string;
  caseStudyMarkdown: string;
  caseStudyHtml: string;
  coverImageUrl: string;
  techStack: string[];
  gallery: string[];
  role: string;
  duration: string;
  outcomes: string;
  metrics: Record<string, string>;
  links: Record<string, string>;
  publishedAt?: string;
  status: string;
}

export interface Post {
  id: string;
  slug: string;
  title: string;
  summary: string;
  contentHtml: string;
  coverImageUrl: string;
  tags: string[];
  publishedAt?: string;
  readingTimeMinutes: number;
}

export interface Talk {
  id: string;
  title: string;
  event: string;
  date: string;
  location: string;
  slideUrl?: string;
  videoUrl?: string;
}

export interface Testimonial {
  id: string;
  authorName: string;
  authorRole: string;
  avatarUrl: string;
  quote: string;
  link?: string;
}

export interface Skill {
  id: string;
  name: string;
  area: string;
  level: number;
  years: number;
}

export interface TimelineItem {
  id: string;
  type: string;
  title: string;
  org: string;
  start: string;
  end?: string;
  description: string;
}

export interface PagedResult<T> {
  items: T[];
  page: number;
  pageSize: number;
  totalCount: number;
}

@Injectable({ providedIn: 'root' })
export class ApiService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = environment.apiUrl;

  getFeaturedProjects(): Observable<Project[]> {
    return this.http.get<Project[]>(`${this.baseUrl}/projects/featured`);
  }

  getProjects(stack?: string, page = 1, pageSize = 9): Observable<PagedResult<Project>> {
    const params = new URLSearchParams();
    if (stack) params.append('stack', stack);
    params.append('page', page.toString());
    params.append('pageSize', pageSize.toString());
    return this.http.get<PagedResult<Project>>(`${this.baseUrl}/projects?${params.toString()}`);
  }

  getProjectBySlug(slug: string): Observable<Project> {
    return this.http.get<Project>(`${this.baseUrl}/projects/${slug}`);
  }

  getTalks(): Observable<Talk[]> {
    return this.http.get<Talk[]>(`${this.baseUrl}/talks`);
  }

  getTestimonials(): Observable<Testimonial[]> {
    return this.http.get<Testimonial[]>(`${this.baseUrl}/testimonials`);
  }

  getSkills(): Observable<Skill[]> {
    return this.http.get<Skill[]>(`${this.baseUrl}/skills`);
  }

  getTimeline(): Observable<TimelineItem[]> {
    return this.http.get<TimelineItem[]>(`${this.baseUrl}/timeline`);
  }

  getPosts(page = 1): Observable<PagedResult<Post>> {
    return this.http.get<PagedResult<Post>>(`${this.baseUrl}/posts?page=${page}`);
  }

  getPost(slug: string): Observable<Post> {
    return this.http.get<Post>(`${this.baseUrl}/posts/${slug}`);
  }

  sendContact(data: { name: string; email: string; message: string }): Observable<unknown> {
    return this.http.post(`${this.baseUrl}/contact`, data);
  }
}
