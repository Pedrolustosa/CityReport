import { ChangeDetectionStrategy, Component, DestroyRef, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { TranslatePipe } from '@ngx-translate/core';
import { toApiProblem } from '../../core/models/api-problem';
import { AuthService } from '../../core/services/auth.service';
import { ErrorMessageService } from '../../core/services/error-message.service';
import { AuthLayout } from '../../layout/auth-layout';
import { FieldError } from '../../shared/forms/field-error';
import { applyServerErrors } from '../../shared/forms/server-errors';
import { matchesField, mustBeTrue, notFuture, passwordStrength, phoneNumber } from '../../shared/forms/validators';
import { PhoneInput } from '../../shared/phone/phone-input';

@Component({
  selector: 'app-register-page',
  imports: [ReactiveFormsModule, RouterLink, TranslatePipe, AuthLayout, FieldError, PhoneInput],
  changeDetection: ChangeDetectionStrategy.Default,
  template: `
    <app-auth-layout>
      @if (registeredEmail(); as email) {
        <h2 class="mb-2 text-lg font-semibold">{{ 'auth.register.successTitle' | translate }}</h2>
        <p class="mb-4 text-sm text-slate-600 dark:text-slate-300">{{ 'auth.register.successText' | translate: { email: email } }}</p>
        <a routerLink="/login" class="btn btn-primary w-full">{{ 'auth.register.goToLogin' | translate }}</a>
      } @else {
        <h2 class="mb-4 text-lg font-semibold">{{ 'auth.register.title' | translate }}</h2>
        <form [formGroup]="form" (ngSubmit)="submit()" class="flex flex-col gap-4" novalidate>
          <div>
            <label class="label" for="displayName">{{ 'auth.displayName' | translate }}</label>
            <input id="displayName" class="input" formControlName="displayName" autocomplete="name" />
            <app-field-error [control]="form.controls.displayName" />
          </div>
          <div>
            <label class="label" for="email">{{ 'auth.email' | translate }}</label>
            <input id="email" class="input" type="email" formControlName="email" autocomplete="email" />
            <app-field-error [control]="form.controls.email" />
          </div>
          <div>
            <label class="label" for="dateOfBirth">{{ 'auth.dateOfBirth' | translate }}</label>
            <input id="dateOfBirth" class="input" type="date" formControlName="dateOfBirth" />
            <app-field-error [control]="form.controls.dateOfBirth" />
          </div>
          <div>
            <label class="label">{{ 'auth.phone' | translate }}</label>
            <app-phone-input formControlName="phoneNumber" />
            <app-field-error [control]="form.controls.phoneNumber" />
          </div>
          <div>
            <label class="label" for="password">{{ 'auth.password' | translate }}</label>
            <input id="password" class="input" type="password" formControlName="password" autocomplete="new-password" />
            <app-field-error [control]="form.controls.password" />
          </div>
          <div>
            <label class="label" for="confirmPassword">{{ 'auth.confirmPassword' | translate }}</label>
            <input id="confirmPassword" class="input" type="password" formControlName="confirmPassword" autocomplete="new-password" />
            <app-field-error [control]="form.controls.confirmPassword" />
          </div>
          <div>
            <label class="flex items-center gap-2 text-sm">
              <input type="checkbox" formControlName="acceptTerms" />
              {{ 'auth.acceptTerms' | translate }}
            </label>
            <app-field-error [control]="form.controls.acceptTerms" />
          </div>
          <div>
            <label class="flex items-center gap-2 text-sm">
              <input type="checkbox" formControlName="acceptPrivacyPolicy" />
              {{ 'auth.acceptPrivacy' | translate }}
            </label>
            <app-field-error [control]="form.controls.acceptPrivacyPolicy" />
          </div>

          @if (errorMessage(); as message) {
            <p class="rounded-lg bg-red-50 p-3 text-sm text-red-700 dark:bg-red-950 dark:text-red-300" role="alert">{{ message }}</p>
          }

          <button type="submit" class="btn btn-primary" [disabled]="submitting()">{{ 'auth.register.submit' | translate }}</button>
        </form>
        <p class="mt-4 text-center text-sm">
          <a routerLink="/login" class="text-brand-600 hover:underline">{{ 'auth.register.haveAccount' | translate }}</a>
        </p>
      }
    </app-auth-layout>
  `
})
export class RegisterPage {
  private readonly fb = inject(FormBuilder).nonNullable;
  private readonly auth = inject(AuthService);
  private readonly errors = inject(ErrorMessageService);

  protected readonly submitting = signal(false);
  protected readonly errorMessage = signal<string | null>(null);
  protected readonly registeredEmail = signal<string | null>(null);

  protected readonly form = this.fb.group({
    displayName: ['', [Validators.required, Validators.maxLength(100)]],
    email: ['', [Validators.required, Validators.email, Validators.maxLength(256)]],
    dateOfBirth: ['', [notFuture]],
    phoneNumber: ['', [phoneNumber]],
    password: ['', [Validators.required, passwordStrength]],
    confirmPassword: ['', [Validators.required, matchesField('password')]],
    acceptTerms: [false, [mustBeTrue]],
    acceptPrivacyPolicy: [false, [mustBeTrue]]
  });

  constructor() {
    this.form.controls.password.valueChanges
      .pipe(takeUntilDestroyed(inject(DestroyRef)))
      .subscribe(() => this.form.controls.confirmPassword.updateValueAndValidity());
  }

  protected submit(): void {
    this.form.markAllAsTouched();
    if (this.form.invalid) {
      return;
    }

    const value = this.form.getRawValue();
    this.submitting.set(true);
    this.errorMessage.set(null);
    this.auth
      .register({
        email: value.email,
        password: value.password,
        displayName: value.displayName,
        dateOfBirth: value.dateOfBirth || null,
        phoneNumber: value.phoneNumber || null,
        acceptTerms: value.acceptTerms,
        acceptPrivacyPolicy: value.acceptPrivacyPolicy
      })
      .subscribe({
        next: (response) => {
          this.submitting.set(false);
          this.registeredEmail.set(response.email);
        },
        error: (error: unknown) => {
          this.submitting.set(false);
          const problem = toApiProblem(error);
          if (!applyServerErrors(this.form, problem)) {
            this.errorMessage.set(this.errors.messageFor(problem));
          }
        }
      });
  }
}
