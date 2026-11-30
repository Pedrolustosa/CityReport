import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Role, RolesOverview } from '../models/role.models';

@Injectable({ providedIn: 'root' })
export class RolesService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.apiUrl}/roles`;

  list(): Observable<RolesOverview> {
    return this.http.get<RolesOverview>(this.baseUrl);
  }

  updatePermissions(name: string, permissions: string[]): Observable<Role> {
    return this.http.put<Role>(`${this.baseUrl}/${encodeURIComponent(name)}/permissions`, { permissions });
  }
}
