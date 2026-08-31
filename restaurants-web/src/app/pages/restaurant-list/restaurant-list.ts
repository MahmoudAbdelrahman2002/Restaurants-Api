import { Component, inject, OnInit, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from '../../core/auth.service';
import { RestaurantsService } from '../../core/restaurants.service';
import { RestaurantDto } from '../../models/api';
import { apiErrorMessage } from '../../core/api-error';

@Component({
  selector: 'app-restaurant-list',
  imports: [ReactiveFormsModule],
  templateUrl: './restaurant-list.html',
  styleUrl: './restaurant-list.css'
})
export class RestaurantList implements OnInit {
  private readonly restaurantsApi = inject(RestaurantsService);
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);
  private readonly fb = inject(FormBuilder);

  readonly restaurants = signal<RestaurantDto[]>([]);
  readonly loading = signal(true);
  readonly error = signal<string | null>(null);
  readonly form = this.fb.nonNullable.group({ searchPhrase: [''] });

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.loading.set(true);
    this.error.set(null);
    this.restaurantsApi.list(this.form.controls.searchPhrase.value || undefined).subscribe({
      next: (items) => {
        this.restaurants.set(items);
        this.loading.set(false);
      },
      error: (err) => {
        this.loading.set(false);
        this.error.set(apiErrorMessage(err));
      }
    });
  }

  open(id: number): void {
    if (!this.auth.isLoggedIn()) {
      void this.router.navigate(['/login']);
      return;
    }
    void this.router.navigate(['/restaurants', id]);
  }
}
