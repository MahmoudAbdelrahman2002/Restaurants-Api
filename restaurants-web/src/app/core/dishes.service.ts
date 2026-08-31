import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../environments/environment';
import { DishDto } from '../models/api';

@Injectable({ providedIn: 'root' })
export class DishesService {
  constructor(private http: HttpClient) {}

  private url(restaurantId: number) {
    return `${environment.apiBaseUrl}/api/restaurants/${restaurantId}/dishes`;
  }

  list(restaurantId: number) {
    return this.http.get<DishDto[]>(this.url(restaurantId));
  }

  create(restaurantId: number, body: { name: string; description: string; kiloCalories: number | null; price: number }) {
    return this.http.post(this.url(restaurantId), { ...body, restaurantId });
  }

  deleteAll(restaurantId: number) {
    return this.http.delete(this.url(restaurantId));
  }
}
