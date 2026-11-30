import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { UserStats } from '../models/dashboard.models';

@Injectable({ providedIn: 'root' })
export class DashboardService {
  private readonly http = inject(HttpClient);

  userStats(): Observable<UserStats> {
    return this.http.get<UserStats>(`${environment.apiUrl}/dashboard/user-stats`);
  }
}
