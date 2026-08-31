import { DecimalPipe } from '@angular/common';
import { Component, inject, OnInit, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { AuthService } from '../../core/auth.service';
import { DishesService } from '../../core/dishes.service';
import { RestaurantsService } from '../../core/restaurants.service';
import { ToastService } from '../../core/toast.service';
import { RestaurantDto } from '../../models/api';
import { apiErrorMessage } from '../../core/api-error';

@Component({
  selector: 'app-restaurant-detail',
  imports: [ReactiveFormsModule, RouterLink, DecimalPipe],
  templateUrl: './restaurant-detail.html',
  styleUrl: './restaurant-detail.css'
})
export class RestaurantDetail implements OnInit {
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly restaurantsApi = inject(RestaurantsService);
  private readonly dishesApi = inject(DishesService);
  private readonly toast = inject(ToastService);
  private readonly fb = inject(FormBuilder);
  readonly auth = inject(AuthService);

  readonly restaurant = signal<RestaurantDto | null>(null);
  readonly loading = signal(true);
  readonly error = signal<string | null>(null);
  readonly dishError = signal<string | null>(null);
  readonly canManage = this.auth.hasAnyRole('Admin', 'Owner');
  readonly canDeleteAny = this.auth.hasRole('Admin');

  readonly dishForm = this.fb.nonNullable.group({
    name: ['', Validators.required],
    description: ['', Validators.required],
    kiloCalories: [0],
    price: [0, Validators.required]
  });

  get id(): number {
    return Number(this.route.snapshot.paramMap.get('id'));
  }

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.loading.set(true);
    this.restaurantsApi.getById(this.id).subscribe({
      next: (restaurant) => {
        this.restaurant.set(restaurant);
        this.loading.set(false);
      },
      error: (err) => {
        this.loading.set(false);
        this.error.set(apiErrorMessage(err));
      }
    });
  }

  addDish(): void {
    if (this.dishForm.invalid) {
      this.dishForm.markAllAsTouched();
      return;
    }
    this.dishError.set(null);
    const value = this.dishForm.getRawValue();
    this.dishesApi
      .create(this.id, {
        name: value.name,
        description: value.description,
        kiloCalories: value.kiloCalories || null,
        price: value.price
      })
      .subscribe({
        next: () => {
          this.toast.show('Dish added.', 'ok');
          this.dishForm.reset({ name: '', description: '', kiloCalories: 0, price: 0 });
          this.load();
        },
        error: (err) => this.dishError.set(apiErrorMessage(err))
      });
  }

  uploadLogo(event: Event): void {
    const input = event.target as HTMLInputElement;
    const file = input.files?.[0];
    if (!file) {
      return;
    }
    this.restaurantsApi.uploadLogo(this.id, file).subscribe({
      next: () => this.toast.show('Logo uploaded.', 'ok'),
      error: (err) => this.toast.show(apiErrorMessage(err), 'error')
    });
  }

  deleteAllDishes(): void {
    if (!confirm('Delete ALL dishes for this restaurant?')) {
      return;
    }
    this.dishesApi.deleteAll(this.id).subscribe({
      next: () => {
        this.toast.show('All dishes deleted.', 'ok');
        this.load();
      },
      error: (err) => this.toast.show(apiErrorMessage(err), 'error')
    });
  }

  deleteRestaurant(): void {
    if (!confirm('Delete this restaurant?')) {
      return;
    }
    this.restaurantsApi.delete(this.id).subscribe({
      next: () => {
        this.toast.show('Restaurant deleted.', 'ok');
        void this.router.navigate(['/']);
      },
      error: (err) => this.toast.show(apiErrorMessage(err), 'error')
    });
  }
}
