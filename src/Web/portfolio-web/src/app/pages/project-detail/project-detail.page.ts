import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute } from '@angular/router';
import { ApiService, Project } from '../../services/api.service';
import { ProjectGalleryComponent } from '../../components/project-gallery/project-gallery.component';
import { ShareButtonsComponent } from '../../components/share-buttons/share-buttons.component';

@Component({
  standalone: true,
  selector: 'app-project-detail',
  imports: [CommonModule, ProjectGalleryComponent, ShareButtonsComponent],
  templateUrl: './project-detail.page.html',
  styleUrls: ['./project-detail.page.scss']
})
export class ProjectDetailPage implements OnInit {
  private readonly api = inject(ApiService);
  private readonly route = inject(ActivatedRoute);

  readonly project = signal<Project | null>(null);

  ngOnInit(): void {
    const slug = this.route.snapshot.paramMap.get('slug')!;
    this.api.getProjectBySlug(slug).subscribe(res => this.project.set(res));
  }
}
