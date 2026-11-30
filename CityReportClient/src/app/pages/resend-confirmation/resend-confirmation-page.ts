import { ChangeDetectionStrategy, Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { TranslatePipe } from '@ngx-translate/core';
import { toApiProblem } from '../../core/models/api-problem';
import { AuthService } from '../../core/services/auth.service';
import { ErrorMessageService } from '../../core/services/error-message.service';
import { AuthLayout } from '../../layout/auth-layout';
import { FieldError } from '../../shared/forms/field-error';

@Component({
  selector: 'app-resend-confirmation-page',
  imports: [ReactiveFormsModule, RouterLink, TranslatePipe, AuthLayout, FieldError],
  changeDetection: ChangeDetectionStrategy.Default,
  template: `
    <app-auth-layout>
      <h2 class="mb-2 text-lg font-semibold">{{ 'auth.resend.title' | translate }}</h2>
      @if (sent()) {
        <p class="mb-4 text-sm text-green-700 dark:text-green-300">{{ 'auth.resend.sent' | translate }}</p>
      } @else {
        <p class="mb-4 text-sm text-slate-500">{{ 'auth.resend.description' | translate }}</p>
        <form [formGroup]="form" (ngSubmit)="submit()" class="flex flex-col gap-4" novalidate>
          <div>
            <label class="label" for="email">{{ 'auth.email' | translate }}</label>
            <input id="email" class="input" type="email" formControlName="email" />
            <app-field-error [control]="form.controls.email" />
          </div>
          @if (errorMessage(); as message) {
            <p class="rounded-lg bg-red-50 p-3 text-sm text-red-700 dark:bg-red-950 dark:text-red-300" role="alert">{{ message }}</p>
          }
          <button type="submit" class="btn btn-primary" [disabled]="submitting()">{{ 'auth.resend.submit' | translate }}</button>
        </form>
      }
      <p class="mt-4 text-center text-sm">
        <a routerLink="/login" class="text-brand-600 hover:underline">{{ 'auth.resend.back' | translate }}</a>
      </p>
    </app-auth-layout>
  `
})
export class ResendConfirmationPage {
  private readonly fb = inject(FormBuilder).nonNullable;
  private readonly auth = inject(AuthService);
  private readonly errors = inject(ErrorMessageService);

  protected readonly submitting = signal(false);
  protected readonly sent = signal(false);
  protected readonly errorMessage = signal<string | null>(null);

  protected readonly form = this.fb.group({
    email: ['', [Validators.required, Validators.email]]
  });

  protected submit(): void {
    this.form.markAllAsTouched();
    if (this.form.invalid) {
      return;
    }

    this.submitting.set(true);
    this.errorMessage.set(null);
    this.auth.resendConfirmation(this.form.getRawValue().email).subscribe({
      next: () => {
        this.submitting.set(false);
        this.sent.set(true);
      },
      error: (error: unknown) => {
        this.submitting.set(false);
        this.errorMessage.set(this.errors.messageFor(toApiProblem(error)));
      }
    });
  }
}
