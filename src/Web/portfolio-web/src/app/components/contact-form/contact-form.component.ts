import { Component, EventEmitter, Output, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';

@Component({
  selector: 'app-contact-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './contact-form.component.html'
})
export class ContactFormComponent {
  private readonly fb = inject(FormBuilder);
  @Output() submitMessage = new EventEmitter<{ name: string; email: string; message: string }>();
  readonly sending = signal(false);

  form = this.fb.group({
    name: ['', [Validators.required, Validators.maxLength(80)]],
    email: ['', [Validators.required, Validators.email]],
    message: ['', [Validators.required, Validators.maxLength(1000)]]
  });

  submit(): void {
    if (this.form.invalid || this.sending()) {
      this.form.markAllAsTouched();
      return;
    }
    this.sending.set(true);
    this.submitMessage.emit(this.form.value as { name: string; email: string; message: string });
  }

  reset(): void {
    this.form.reset();
    this.sending.set(false);
  }
}
