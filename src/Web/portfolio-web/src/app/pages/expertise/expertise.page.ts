import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ApiService, Skill } from '../../services/api.service';
import { SkillMatrixComponent } from '../../components/skill-matrix/skill-matrix.component';

@Component({
  standalone: true,
  selector: 'app-expertise-page',
  imports: [CommonModule, SkillMatrixComponent],
  templateUrl: './expertise.page.html'
})
export class ExpertisePage implements OnInit {
  private readonly api = inject(ApiService);
  readonly skills = signal<Skill[]>([]);

  ngOnInit(): void {
    this.api.getSkills().subscribe(res => this.skills.set(res));
  }
}
