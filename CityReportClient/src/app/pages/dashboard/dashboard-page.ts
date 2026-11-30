import { ChangeDetectionStrategy, Component, DestroyRef, ElementRef, computed, effect, inject, signal, viewChild } from '@angular/core';
import { TranslatePipe, TranslateService } from '@ngx-translate/core';
import { Chart, registerables } from 'chart.js';
import { Permissions } from '../../core/constants/permissions';
import { toApiProblem } from '../../core/models/api-problem';
import { UserStats } from '../../core/models/dashboard.models';
import { AuthService } from '../../core/services/auth.service';
import { DashboardService } from '../../core/services/dashboard.service';
import { ErrorMessageService } from '../../core/services/error-message.service';
import { LanguageService } from '../../core/services/language.service';
import { ThemeService } from '../../core/services/theme.service';
import { ToastService } from '../../core/services/toast.service';

Chart.register(...registerables);

@Component({
  selector: 'app-dashboard-page',
  imports: [TranslatePipe],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <h1 class="mb-1 text-2xl font-semibold">{{ 'dashboard.welcome' | translate: { name: auth.user()?.displayName } }}</h1>
    <p class="mb-6 text-sm text-slate-500">{{ 'dashboard.subtitle' | translate }}</p>

    @if (canViewStats()) {
      @if (stats(); as data) {
        <div class="mb-6 grid grid-cols-2 gap-4 lg:grid-cols-4">
          @for (card of cards(); track card.key) {
            <div class="card">
              <p class="text-sm text-slate-500">{{ card.key | translate }}</p>
              <p class="mt-1 text-3xl font-semibold">{{ card.value }}</p>
            </div>
          }
        </div>
        <div class="card">
          <h2 class="mb-3 text-sm font-medium text-slate-500">{{ 'dashboard.registrations' | translate }}</h2>
          <div class="h-72"><canvas #chart></canvas></div>
        </div>
      } @else {
        <p class="text-sm text-slate-500">{{ 'common.loading' | translate }}</p>
      }
    } @else {
      <div class="card">
        <p class="text-sm text-slate-600 dark:text-slate-300">{{ 'dashboard.memberHint' | translate }}</p>
      </div>
    }
  `
})
export class DashboardPage {
  protected readonly auth = inject(AuthService);
  private readonly dashboard = inject(DashboardService);
  private readonly errors = inject(ErrorMessageService);
  private readonly toast = inject(ToastService);
  private readonly translate = inject(TranslateService);
  private readonly language = inject(LanguageService);
  private readonly theme = inject(ThemeService);
  private readonly destroyRef = inject(DestroyRef);

  protected readonly stats = signal<UserStats | null>(null);
  protected readonly canViewStats = computed(() => this.auth.hasPermission(Permissions.usersView));
  protected readonly cards = computed(() => {
    const data = this.stats();
    return data
      ? [
          { key: 'dashboard.total', value: data.total },
          { key: 'dashboard.active', value: data.active },
          { key: 'dashboard.inactive', value: data.inactive },
          { key: 'dashboard.unconfirmed', value: data.unconfirmed }
        ]
      : [];
  });

  private readonly canvas = viewChild<ElementRef<HTMLCanvasElement>>('chart');
  private chart: Chart | null = null;

  constructor() {
    if (this.canViewStats()) {
      this.dashboard.userStats().subscribe({
        next: (data) => this.stats.set(data),
        error: (error: unknown) => this.toast.error(this.errors.messageFor(toApiProblem(error)))
      });
    }

    effect(() => {
      const data = this.stats();
      const element = this.canvas();
      const dark = this.theme.theme() === 'dark';
      this.language.current();
      if (data && element) {
        this.render(element.nativeElement, data, dark);
      }
    });

    this.destroyRef.onDestroy(() => this.chart?.destroy());
  }

  private render(element: HTMLCanvasElement, data: UserStats, dark: boolean): void {
    this.chart?.destroy();
    const text = dark ? '#cbd5e1' : '#475569';
    const grid = dark ? '#1e293b' : '#e2e8f0';
    this.chart = new Chart(element, {
      type: 'bar',
      data: {
        labels: data.registrations.map((item) => item.month),
        datasets: [
          {
            label: this.translate.instant('dashboard.registrations'),
            data: data.registrations.map((item) => item.count),
            backgroundColor: '#3b82f6',
            borderRadius: 4
          }
        ]
      },
      options: {
        responsive: true,
        maintainAspectRatio: false,
        plugins: { legend: { labels: { color: text } } },
        scales: {
          x: { ticks: { color: text }, grid: { color: grid } },
          y: { beginAtZero: true, ticks: { color: text, precision: 0 }, grid: { color: grid } }
        }
      }
    });
  }
}
