import { ChangeDetectionStrategy, Component, computed, inject, signal } from '@angular/core';
import { TranslatePipe, TranslateService } from '@ngx-translate/core';
import { Permissions } from '../../core/constants/permissions';
import { toApiProblem } from '../../core/models/api-problem';
import { RolesOverview } from '../../core/models/role.models';
import { AuthService } from '../../core/services/auth.service';
import { ErrorMessageService } from '../../core/services/error-message.service';
import { RolesService } from '../../core/services/roles.service';
import { ToastService } from '../../core/services/toast.service';

@Component({
  selector: 'app-roles-page',
  imports: [TranslatePipe],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <h1 class="mb-4 text-2xl font-semibold">{{ 'roles.title' | translate }}</h1>
    @if (overview(); as data) {
      <div class="grid grid-cols-1 gap-4 lg:grid-cols-2">
        @for (role of data.roles; track role.name) {
          <section class="card">
            <header class="mb-3 flex items-center justify-between">
              <h2 class="text-lg font-semibold">{{ role.name }}</h2>
              @if (role.isLocked) {
                <span class="rounded bg-slate-200 px-2 py-0.5 text-xs text-slate-700">{{ 'roles.locked' | translate }}</span>
              }
            </header>
            <ul class="mb-4 grid grid-cols-1 gap-1 sm:grid-cols-2">
              @for (permission of data.availablePermissions; track permission) {
                <li>
                  <label class="flex items-center gap-2 text-sm">
                    <input
                      type="checkbox"
                      [checked]="isSelected(role.name, permission)"
                      [disabled]="role.isLocked || !canUpdate()"
                      (change)="toggle(role.name, permission)"
                    />
                    {{ permission }}
                  </label>
                </li>
              }
            </ul>
            @if (!role.isLocked && canUpdate()) {
              <button type="button" class="btn btn-primary" [disabled]="savingRole() === role.name" (click)="save(role.name)">
                {{ 'common.save' | translate }}
              </button>
            }
          </section>
        }
      </div>
    } @else {
      <p class="text-sm text-slate-500">{{ 'common.loading' | translate }}</p>
    }
  `
})
export class RolesPage {
  private readonly auth = inject(AuthService);
  private readonly service = inject(RolesService);
  private readonly errors = inject(ErrorMessageService);
  private readonly toast = inject(ToastService);
  private readonly translate = inject(TranslateService);

  protected readonly overview = signal<RolesOverview | null>(null);
  protected readonly drafts = signal<Record<string, string[]>>({});
  protected readonly savingRole = signal<string | null>(null);
  protected readonly canUpdate = computed(() => this.auth.hasPermission(Permissions.rolesUpdate));

  constructor() {
    this.service.list().subscribe({
      next: (data) => {
        this.overview.set(data);
        this.drafts.set(Object.fromEntries(data.roles.map((role) => [role.name, [...role.permissions]])));
      },
      error: (error: unknown) => this.toast.error(this.errors.messageFor(toApiProblem(error)))
    });
  }

  protected isSelected(role: string, permission: string): boolean {
    return this.drafts()[role]?.includes(permission) ?? false;
  }

  protected toggle(role: string, permission: string): void {
    this.drafts.update((drafts) => {
      const current = drafts[role] ?? [];
      const next = current.includes(permission) ? current.filter((item) => item !== permission) : [...current, permission];
      return { ...drafts, [role]: next };
    });
  }

  protected save(role: string): void {
    this.savingRole.set(role);
    this.service.updatePermissions(role, this.drafts()[role] ?? []).subscribe({
      next: () => {
        this.savingRole.set(null);
        this.toast.success(this.translate.instant('roles.saved'));
      },
      error: (error: unknown) => {
        this.savingRole.set(null);
        this.toast.error(this.errors.messageFor(toApiProblem(error)));
      }
    });
  }
}
