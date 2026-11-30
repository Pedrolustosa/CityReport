import { ChangeDetectionStrategy, Component, computed, inject, signal } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { TranslatePipe } from '@ngx-translate/core';
import { Permissions } from '../core/constants/permissions';
import { AuthService } from '../core/services/auth.service';
import { AppIcon } from '../shared/icon/app-icon';
import { LanguageSelect } from '../shared/language/language-select';
import { ThemeToggle } from '../shared/theme/theme-toggle';

interface NavItem {
  path: string;
  icon: string;
  labelKey: string;
  permission: string | null;
  exact: boolean;
}

const NAV_ITEMS: NavItem[] = [
  { path: '/', icon: 'chart', labelKey: 'nav.dashboard', permission: null, exact: true },
  { path: '/map', icon: 'map', labelKey: 'nav.map', permission: Permissions.locationView, exact: false },
  { path: '/users', icon: 'users', labelKey: 'nav.users', permission: Permissions.usersView, exact: false },
  { path: '/roles', icon: 'shield', labelKey: 'nav.roles', permission: Permissions.rolesView, exact: false },
  { path: '/profile', icon: 'user', labelKey: 'nav.profile', permission: Permissions.profileView, exact: false }
];

@Component({
  selector: 'app-shell',
  imports: [RouterOutlet, RouterLink, RouterLinkActive, TranslatePipe, AppIcon, LanguageSelect, ThemeToggle],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <div class="flex min-h-screen">
      <aside
        class="fixed inset-y-0 left-0 z-40 w-64 transform border-r border-slate-200 bg-white p-4 transition-transform dark:border-slate-800 dark:bg-slate-900 md:static md:translate-x-0"
        [class.-translate-x-full]="!menuOpen()"
      >
        <div class="mb-6 px-2 text-xl font-bold text-brand-600">CityReport</div>
        <nav class="flex flex-col gap-1">
          @for (item of items(); track item.path) {
            <a
              [routerLink]="item.path"
              routerLinkActive="bg-brand-50 text-brand-700 dark:bg-slate-800 dark:text-brand-100"
              [routerLinkActiveOptions]="{ exact: item.exact }"
              class="flex items-center gap-3 rounded-lg px-3 py-2 text-sm font-medium text-slate-600 hover:bg-slate-100 dark:text-slate-300 dark:hover:bg-slate-800"
              (click)="menuOpen.set(false)"
            >
              <app-icon [name]="item.icon" />
              {{ item.labelKey | translate }}
            </a>
          }
        </nav>
      </aside>

      <div class="flex min-w-0 flex-1 flex-col">
        <header class="flex items-center justify-between gap-3 border-b border-slate-200 bg-white px-4 py-3 dark:border-slate-800 dark:bg-slate-900">
          <button type="button" class="btn btn-secondary !px-2 md:hidden" (click)="menuOpen.set(!menuOpen())" aria-label="Menu">
            <app-icon name="menu" />
          </button>
          <div class="ml-auto flex items-center gap-2">
            <span class="hidden text-sm text-slate-600 dark:text-slate-300 sm:inline">{{ auth.user()?.displayName }}</span>
            <app-language-select />
            <app-theme-toggle />
            <button type="button" class="btn btn-secondary !px-2" (click)="auth.logout()" [attr.aria-label]="'nav.logout' | translate">
              <app-icon name="logout" />
            </button>
          </div>
        </header>
        <main class="flex-1 p-4 md:p-6">
          <router-outlet />
        </main>
      </div>
    </div>
  `
})
export class Shell {
  protected readonly auth = inject(AuthService);
  protected readonly menuOpen = signal(false);
  protected readonly items = computed(() =>
    NAV_ITEMS.filter((item) => item.permission === null || this.auth.hasPermission(item.permission))
  );
}
