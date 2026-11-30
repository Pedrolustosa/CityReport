import { ChangeDetectionStrategy, Component, computed, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { TranslatePipe, TranslateService } from '@ngx-translate/core';
import { Permissions } from '../../core/constants/permissions';
import { toApiProblem } from '../../core/models/api-problem';
import { AuthService } from '../../core/services/auth.service';
import { ErrorMessageService } from '../../core/services/error-message.service';
import { ToastService } from '../../core/services/toast.service';
import { AddressForm } from '../../shared/address/address-form';
import { addressFromGroup, createAddressGroup, patchAddress } from '../../shared/address/address-group';
import { FieldError } from '../../shared/forms/field-error';
import { applyServerErrors } from '../../shared/forms/server-errors';
import { notFuture, phoneNumber } from '../../shared/forms/validators';
import { PhoneInput } from '../../shared/phone/phone-input';

@Component({
  selector: 'app-profile-page',
  imports: [ReactiveFormsModule, TranslatePipe, FieldError, PhoneInput, AddressForm],
  changeDetection: ChangeDetectionStrategy.Default,
  template: `
    <h1 class="mb-4 text-2xl font-semibold">{{ 'profile.title' | translate }}</h1>
    <form [formGroup]="form" (ngSubmit)="submit()" class="flex max-w-3xl flex-col gap-6" novalidate>
      <section class="card grid grid-cols-1 gap-4 sm:grid-cols-2">
        <div class="sm:col-span-2">
          <label class="label" for="email">{{ 'auth.email' | translate }}</label>
          <input id="email" class="input" [value]="auth.user()?.email ?? ''" disabled />
        </div>
        <div>
          <label class="label" for="displayName">{{ 'auth.displayName' | translate }}</label>
          <input id="displayName" class="input" formControlName="displayName" />
          <app-field-error [control]="form.controls.displayName" />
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
          <label class="label" for="profilePictureUrl">{{ 'profile.pictureUrl' | translate }}</label>
          <input id="profilePictureUrl" class="input" type="url" formControlName="profilePictureUrl" placeholder="https://" />
          <app-field-error [control]="form.controls.profilePictureUrl" />
        </div>
      </section>

      <section class="card">
        <label class="mb-4 flex items-center gap-2 text-sm font-medium">
          <input type="checkbox" [checked]="hasAddress()" (change)="toggleAddress($event)" />
          {{ 'profile.hasAddress' | translate }}
        </label>
        @if (hasAddress()) {
          <app-address-form [group]="addressGroup" />
        }
      </section>

      <div>
        <button type="submit" class="btn btn-primary" [disabled]="saving() || !canUpdate()">{{ 'common.save' | translate }}</button>
      </div>
    </form>
  `
})
export class ProfilePage {
  private readonly fb = inject(FormBuilder).nonNullable;
  protected readonly auth = inject(AuthService);
  private readonly errors = inject(ErrorMessageService);
  private readonly toast = inject(ToastService);
  private readonly translate = inject(TranslateService);

  protected readonly addressGroup = createAddressGroup(this.fb);
  protected readonly saving = signal(false);
  protected readonly hasAddress = signal(false);
  protected readonly canUpdate = computed(() => this.auth.hasPermission(Permissions.profileUpdate));

  protected readonly form = this.fb.group({
    displayName: ['', [Validators.required, Validators.maxLength(100)]],
    dateOfBirth: ['', [notFuture]],
    phoneNumber: ['', [phoneNumber]],
    profilePictureUrl: ['', [Validators.pattern(/^https?:\/\/.+/i), Validators.maxLength(500)]],
    address: this.addressGroup
  });

  constructor() {
    this.fillFromUser();
  }

  protected toggleAddress(event: Event): void {
    this.hasAddress.set((event.target as HTMLInputElement).checked);
    this.syncAddressState();
  }

  protected submit(): void {
    this.form.markAllAsTouched();
    if (this.form.invalid) {
      return;
    }

    const value = this.form.getRawValue();
    this.saving.set(true);
    this.auth
      .updateProfile({
        displayName: value.displayName,
        dateOfBirth: value.dateOfBirth || null,
        phoneNumber: value.phoneNumber || null,
        profilePictureUrl: value.profilePictureUrl || null,
        address: this.hasAddress() ? addressFromGroup(this.addressGroup) : null
      })
      .subscribe({
        next: () => {
          this.saving.set(false);
          this.toast.success(this.translate.instant('profile.saved'));
        },
        error: (error: unknown) => {
          this.saving.set(false);
          const problem = toApiProblem(error);
          if (!applyServerErrors(this.form, problem)) {
            this.toast.error(this.errors.messageFor(problem));
          }
        }
      });
  }

  private fillFromUser(): void {
    const user = this.auth.user();
    if (!user) {
      return;
    }

    this.form.patchValue({
      displayName: user.displayName,
      dateOfBirth: user.dateOfBirth ?? '',
      phoneNumber: user.phoneNumber ?? '',
      profilePictureUrl: user.profilePictureUrl ?? ''
    });
    patchAddress(this.addressGroup, user.address);
    this.hasAddress.set(user.address !== null);
    this.syncAddressState();
  }

  private syncAddressState(): void {
    if (this.hasAddress()) {
      this.addressGroup.enable();
    } else {
      this.addressGroup.disable();
    }
  }
}
