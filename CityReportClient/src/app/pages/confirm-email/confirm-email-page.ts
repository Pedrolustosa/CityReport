import { ChangeDetectionStrategy, Component, inject, signal } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { TranslatePipe } from '@ngx-translate/core';
import { toApiProblem } from '../../core/models/api-problem';
import { AuthService } from '../../core/services/auth.service';
import { ErrorMessageService } from '../../core/services/error-message.service';
import { AuthLayout } from '../../layout/auth-layout';

type ConfirmState = 'loading' | 'success' | 'error';

@Component({
  selector: 'app-confirm-email-page',
  imports: [RouterLink, TranslatePipe, AuthLayout],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <app-auth-layout>
      <h2 class="mb-2 text-lg font-semibold">{{ 'auth.confirm.title' | translate }}</h2>
      @switch (state()) {
        @case ('loading') {
          <p class="text-sm text-slate-500">{{ 'common.loading' | translate }}</p>
        }
        @case ('success') {
          <p class="mb-4 text-sm text-green-700 dark:text-green-300">{{ 'auth.confirm.success' | translate }}</p>
          <a routerLink="/login" class="btn btn-primary w-full">{{ 'auth.register.goToLogin' | translate }}</a>
        }
        @case ('error') {
          <p class="mb-4 text-sm text-red-700 dark:text-red-300" role="alert">{{ message() }}</p>
          <a routerLink="/resend-confirmation" class="btn btn-secondary w-full">{{ 'auth.login.resend' | translate }}</a>
        }
      }
    </app-auth-layout>
  `
})
export class ConfirmEmailPage {
  private readonly auth = inject(AuthService);
  private readonly errors = inject(ErrorMessageService);

  protected readonly state = signal<ConfirmState>('loading');
  protected readonly message = signal('');

  constructor() {
    const params = inject(ActivatedRoute).snapshot.queryParamMap;
    const userId = params.get('userId');
    const token = params.get('token');

    if (!userId || !token) {
      this.fail({ status: 400, code: 'invalid_confirmation_token', errors: {}, retryAfterSeconds: null });
      return;
    }

    this.auth.confirmEmail(userId, token).subscribe({
      next: () => this.state.set('success'),
      error: (error: unknown) => this.fail(toApiProblem(error))
    });
  }

  private fail(problem: ReturnType<typeof toApiProblem>): void {
    this.message.set(this.errors.messageFor(problem));
    this.state.set('error');
  }
}
