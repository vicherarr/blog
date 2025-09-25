import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ContactFormComponent } from '../../components/contact-form/contact-form.component';
import { ApiService } from '../../services/api.service';

@Component({
  standalone: true,
  selector: 'app-contact-page',
  imports: [CommonModule, ContactFormComponent],
  templateUrl: './contact.page.html'
})
export class ContactPage {
  private readonly api = inject(ApiService);
  messageSent = false;

  onSubmit(data: { name: string; email: string; message: string }): void {
    this.api.sendContact(data).subscribe(() => (this.messageSent = true));
  }
}
