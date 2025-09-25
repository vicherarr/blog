import { Component, Input, computed } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Skill } from '../../services/api.service';

@Component({
  selector: 'app-skill-matrix',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './skill-matrix.component.html',
  styleUrls: ['./skill-matrix.component.scss']
})
export class SkillMatrixComponent {
  @Input() set skills(value: Skill[]) {
    this._skills = value ?? [];
  }
  private _skills: Skill[] = [];

  readonly groups = computed(() => {
    const map = new Map<string, Skill[]>();
    for (const skill of this._skills) {
      const bucket = map.get(skill.area) ?? [];
      bucket.push(skill);
      map.set(skill.area, bucket.sort((a, b) => b.level - a.level));
    }
    return Array.from(map.entries());
  });
}
