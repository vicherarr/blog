import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ApiService, PagedResult, Project } from '../../services/api.service';
import { ProjectCardComponent } from '../../components/project-card/project-card.component';

@Component({
  standalone: true,
  selector: 'app-projects-page',
  imports: [CommonModule, ProjectCardComponent],
  templateUrl: './projects.page.html',
  styleUrls: ['./projects.page.scss']
})
export class ProjectsPage implements OnInit {
  private readonly api = inject(ApiService);
  readonly projects = signal<Project[]>([]);
  readonly stackFilter = signal<string>('');

  ngOnInit(): void {
    this.load();
  }

  applyFilter(stack: string): void {
    this.stackFilter.set(stack);
    this.load();
  }

  private load(): void {
    this.api.getProjects(this.stackFilter() || undefined).subscribe((result: PagedResult<Project>) => this.projects.set(result.items));
  }
}
