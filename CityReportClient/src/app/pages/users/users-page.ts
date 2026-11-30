import { DatePipe } from '@angular/common';
import { ChangeDetectionStrategy, Component, computed, inject, signal } from '@angular/core';
import { TranslatePipe } from '@ngx-translate/core';
import { Permissions } from '../../core/constants/permissions';
import { toApiProblem } from '../../core/models/api-problem';
import { User } from '../../core/models/user.models';
import { AuthService } from '../../core/services/auth.service';
import { ErrorMessageService } from '../../core/services/error-message.service';
import { ToastService } from '../../core/services/toast.service';
import { UsersService } from '../../core/services/users.service';

@Component({
  selector: 'app-users-page',
  imports: [TranslatePipe, DatePipe],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <h1 class="mb-4 text-2xl font-semibold">{{ 'users.title' | translate }}</h1>
    <div class="card overflow-x-auto !p-0">
      <table class="w-full text-left text-sm">
        <thead class="border-b border-slate-200 text-xs uppercase text-slate-500 dark:border-slate-800">
          <tr>
            <th class="px-4 py-3">{{ 'users.name' | translate }}</th>
            <th class="px-4 py-3">{{ 'auth.email' | translate }}</th>
            <th class="px-4 py-3">{{ 'users.roles' | translate }}</th>
            <th class="px-4 py-3">{{ 'users.status' | translate }}</th>
            <th class="px-4 py-3">{{ 'users.createdAt' | translate }}</th>
            <th class="px-4 py-3"></th>
          </tr>
        </thead>
        <tbody>
          @for (user of users(); track user.id) {
            <tr class="border-b border-slate-100 last:border-0 dark:border-slate-800">
              <td class="px-4 py-3 font-medium">{{ user.displayName }}</td>
              <td class="px-4 py-3">
                {{ user.email }}
                @if (!user.emailConfirmed) {
                  <span class="ml-2 rounded bg-amber-100 px-1.5 py-0.5 text-xs text-amber-800">{{ 'users.unconfirmed' | translate }}</span>
                }
              </td>
              <td class="px-4 py-3">{{ user.roles.join(', ') }}</td>
              <td class="px-4 py-3">
                <span
                  class="rounded-full px-2 py-0.5 text-xs font-medium"
                  [class]="user.status === 'Active' ? 'bg-green-100 text-green-800' : 'bg-slate-200 text-slate-700'"
                >
                  {{ (user.status === 'Active' ? 'users.active' : 'users.inactive') | translate }}
                </span>
              </td>
              <td class="px-4 py-3">{{ user.createdAtUtc | date: 'mediumDate' }}</td>
              <td class="px-4 py-3 text-right">
                @if (canUpdate()) {
                  <button
                    type="button"
                    class="btn btn-secondary"
                    [disabled]="user.id === auth.user()?.id || busyId() === user.id"
                    (click)="toggle(user)"
                  >
                    {{ (user.status === 'Active' ? 'users.deactivate' : 'users.activate') | translate }}
                  </button>
                }
              </td>
            </tr>
          } @empty {
            <tr>
              <td colspan="6" class="px-4 py-6 text-center text-slate-500">{{ 'common.empty' | translate }}</td>
            </tr>
          }
        </tbody>
      </table>
    </div>
  `
})
export class UsersPage {
  protected readonly auth = inject(AuthService);
  private readonly service = inject(UsersService);
  private readonly errors = inject(ErrorMessageService);
  private readonly toast = inject(ToastService);

  protected readonly users = signal<User[]>([]);
  protected readonly busyId = signal<string | null>(null);
  protected readonly canUpdate = computed(() => this.auth.hasPermission(Permissions.usersUpdate));

  constructor() {
    this.service.list().subscribe({
      next: (users) => this.users.set(users),
      error: (error: unknown) => this.toast.error(this.errors.messageFor(toApiProblem(error)))
    });
  }

  protected toggle(user: User): void {
    this.busyId.set(user.id);
    this.service.setStatus(user.id, user.status === 'Active' ? 'Inactive' : 'Active').subscribe({
      next: (updated) => {
        this.busyId.set(null);
        this.users.update((items) => items.map((item) => (item.id === updated.id ? updated : item)));
      },
      error: (error: unknown) => {
        this.busyId.set(null);
        this.toast.error(this.errors.messageFor(toApiProblem(error)));
      }
    });
  }
}
