import { Component, inject, OnInit, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { RestaurantsService } from '../../core/restaurants.service';
import { ToastService } from '../../core/toast.service';
import { CATEGORIES, PHONE_PATTERN, RestaurantPayload } from '../../models/api';
import { apiErrorMessage } from '../../core/api-error';

@Component({
  selector: 'app-restaurant-form',
  imports: [ReactiveFormsModule],
  templateUrl: './restaurant-form.html'
})
export class RestaurantForm implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly api = inject(RestaurantsService);
  private readonly toast = inject(ToastService);

  readonly categories = CATEGORIES;
  readonly error = signal<string | null>(null);
  readonly pending = signal(false);
  readonly editId = signal<number | null>(null);

  readonly form = this.fb.nonNullable.group({
    name: ['', [Validators.required, Validators.minLength(3), Validators.maxLength(100)]],
    description: ['', Validators.required],
    category: ['Italian', Validators.required],
    hasDelivery: [false],
    contactEmail: ['', [Validators.required, Validators.email]],
    contactNumber: ['', [Validators.required, Validators.pattern(PHONE_PATTERN)]],
    city: [''],
    street: [''],
    postalCode: ['']
  });

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id');
    if (!id) {
      return;
    }
    this.editId.set(Number(id));
    this.api.getById(Number(id)).subscribe({
      next: (restaurant) => {
        this.form.patchValue({
          name: restaurant.name,
          description: restaurant.description,
          category: restaurant.category,
          hasDelivery: restaurant.hasDelivery,
          city: restaurant.city ?? '',
          street: restaurant.street ?? '',
          postalCode: restaurant.postalCode ?? ''
        });
      },
      error: (err) => this.error.set(apiErrorMessage(err))
    });
  }

  submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    this.pending.set(true);
    this.error.set(null);
    const payload = this.form.getRawValue() as RestaurantPayload;
    const id = this.editId();
    const request = id ? this.api.update(id, payload) : this.api.create(payload);
    request.subscribe({
      next: () => {
        this.toast.show(id ? 'Restaurant updated.' : 'Restaurant created.', 'ok');
        void this.router.navigate(['/']);
      },
      error: (err) => {
        this.pending.set(false);
        this.error.set(apiErrorMessage(err));
      }
    });
  }
}
