import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { IdentityService } from '../../core/identity.service';
import { ToastService } from '../../core/toast.service';
import { ROLES } from '../../models/api';
import { apiErrorMessage } from '../../core/api-error';

@Component({
  selector: 'app-roles',
  imports: [ReactiveFormsModule],
  templateUrl: './roles.html'
})
export class Roles {
  private readonly fb = inject(FormBuilder);
  private readonly identity = inject(IdentityService);
  private readonly toast = inject(ToastService);

  readonly roles = ROLES;
  readonly error = signal<string | null>(null);
  readonly form = this.fb.nonNullable.group({
    userEmail: ['', [Validators.required, Validators.email]],
    roleName: ['Owner', Validators.required]
  });

  assign(): void {
    this.send(true);
  }

  unassign(): void {
    this.send(false);
  }

  private send(assign: boolean): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    this.error.set(null);
    const { userEmail, roleName } = this.form.getRawValue();
    const request = assign
      ? this.identity.assignRole(userEmail, roleName)
      : this.identity.unassignRole(userEmail, roleName);
    request.subscribe({
      next: () => this.toast.show(assign ? 'Role assigned.' : 'Role removed.', 'ok'),
      error: (err) => this.error.set(apiErrorMessage(err))
    });
  }
}
