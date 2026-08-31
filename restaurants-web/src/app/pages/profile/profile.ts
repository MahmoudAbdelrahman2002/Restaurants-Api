import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule } from '@angular/forms';
import { IdentityService } from '../../core/identity.service';
import { ToastService } from '../../core/toast.service';
import { apiErrorMessage } from '../../core/api-error';

@Component({
  selector: 'app-profile',
  imports: [ReactiveFormsModule],
  templateUrl: './profile.html'
})
export class Profile {
  private readonly fb = inject(FormBuilder);
  private readonly identity = inject(IdentityService);
  private readonly toast = inject(ToastService);

  readonly error = signal<string | null>(null);
  readonly form = this.fb.group({
    dateOfBirth: [''],
    nationality: ['']
  });

  submit(): void {
    this.error.set(null);
    const { dateOfBirth, nationality } = this.form.getRawValue();
    this.identity.updateDetails(dateOfBirth || null, nationality || null).subscribe({
      next: () => this.toast.show('Profile updated.', 'ok'),
      error: (err) => this.error.set(apiErrorMessage(err))
    });
  }
}
