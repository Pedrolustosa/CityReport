import { ChangeDetectionStrategy, Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { TranslatePipe } from '@ngx-translate/core';
import { toApiProblem } from '../../core/models/api-problem';
import { AuthService } from '../../core/services/auth.service';
import { ErrorMessageService } from '../../core/services/error-message.service';
import { AuthLayout } from '../../layout/auth-layout';
import { FieldError } from '../../shared/forms/field-error';

@Component({
  selector: 'app-login-page',
  imports: [ReactiveFormsModule, RouterLink, TranslatePipe, AuthLayout, FieldError],
  changeDetection: ChangeDetectionStrategy.Default,
  template: `
    <app-auth-layout>
      <h2 class="mb-4 text-lg font-semibold">{{ 'auth.login.title' | translate }}</h2>
      <form [formGroup]="form" (ngSubmit)="submit()" class="flex flex-col gap-4" novalidate>
        <div>
          <label class="label" for="email">{{ 'auth.email' | translate }}</label>
          <input id="email" class="input" type="email" autocomplete="email" formControlName="email" />
          <app-field-error [control]="form.controls.email" />
        </div>
        <div>
          <label class="label" for="password">{{ 'auth.password' | translate }}</label>
          <input id="password" class="input" type="password" autocomplete="current-password" formControlName="password" />
          <app-field-error [control]="form.controls.password" />
        </div>

        @if (errorMessage(); as message) {
          <p class="rounded-lg bg-red-50 p-3 text-sm text-red-700 dark:bg-red-950 dark:text-red-300" role="alert">{{ message }}</p>
        }

        <button type="submit" class="btn btn-primary" [disabled]="submitting()">{{ 'auth.login.submit' | translate }}</button>
      </form>

      <div class="mt-4 flex flex-col gap-1 text-center text-sm">
        <a routerLink="/register" class="text-brand-600 hover:underline">{{ 'auth.login.createAccount' | translate }}</a>
        <a routerLink="/resend-confirmation" class="text-slate-500 hover:underline">{{ 'auth.login.resend' | translate }}</a>
      </div>
    </app-auth-layout>
  `
})
export class LoginPage {
  private readonly fb = inject(FormBuilder).nonNullable;
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);
  private readonly route = inject(ActivatedRoute);
  private readonly errors = inject(ErrorMessageService);

  protected readonly submitting = signal(false);
  protected readonly errorMessage = signal<string | null>(null);

  protected readonly form = this.fb.group({
    email: ['', [Validators.required, Validators.email]],
    password: ['', [Validators.required]]
  });

  protected submit(): void {
    this.form.markAllAsTouched();
    if (this.form.invalid) {
      return;
    }

    this.submitting.set(true);
    this.errorMessage.set(null);
    this.auth.login(this.form.getRawValue()).subscribe({
      next: () => {
        this.submitting.set(false);
        const returnUrl = this.route.snapshot.queryParamMap.get('returnUrl');
        void this.router.navigateByUrl(returnUrl && returnUrl.startsWith('/') ? returnUrl : '/');
      },
      error: (error: unknown) => {
        this.submitting.set(false);
        this.errorMessage.set(this.errors.messageFor(toApiProblem(error)));
      }
    });
  }
}
