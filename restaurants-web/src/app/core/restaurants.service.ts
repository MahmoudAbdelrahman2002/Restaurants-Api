import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { environment } from '../../environments/environment';
import { RestaurantDto, RestaurantPayload } from '../models/api';

@Injectable({ providedIn: 'root' })
export class RestaurantsService {
  private readonly api = `${environment.apiBaseUrl}/api/restaurants`;

  constructor(private http: HttpClient) {}

  list(searchPhrase?: string) {
    let params = new HttpParams();
    if (searchPhrase) {
      params = params.set('searchPhrase', searchPhrase);
    }
    return this.http.get<RestaurantDto[]>(this.api, { params });
  }

  getById(id: number) {
    return this.http.get<RestaurantDto>(`${this.api}/${id}`);
  }

  create(body: RestaurantPayload) {
    return this.http.post(this.api, body, { observe: 'response' });
  }

  update(id: number, body: RestaurantPayload) {
    return this.http.put(`${this.api}/${id}`, { ...body, id });
  }

  delete(id: number) {
    return this.http.delete(`${this.api}/${id}`);
  }

  uploadLogo(id: number, file: File) {
    const data = new FormData();
    data.append('file', file);
    return this.http.post(`${this.api}/${id}/logo`, data);
  }
}
