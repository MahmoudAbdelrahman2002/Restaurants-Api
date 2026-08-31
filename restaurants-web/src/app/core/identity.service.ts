import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../environments/environment';

@Injectable({ providedIn: 'root' })
export class IdentityService {
  private readonly api = `${environment.apiBaseUrl}/api/identity`;

  constructor(private http: HttpClient) {}

  updateDetails(dateOfBirth: string | null, nationality: string | null) {
    return this.http.patch(`${this.api}/update-details`, { dateOfBirth, nationality });
  }

  assignRole(userEmail: string, roleName: string) {
    return this.http.post(`${this.api}/assign-role`, { userEmail, roleName });
  }

  unassignRole(userEmail: string, roleName: string) {
    return this.http.post(`${this.api}/unassign-role`, { userEmail, roleName });
  }
}
