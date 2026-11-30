import { ChangeDetectionStrategy, Component, DestroyRef, inject, input, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { ReactiveFormsModule } from '@angular/forms';
import { TranslatePipe } from '@ngx-translate/core';
import { toApiProblem } from '../../core/models/api-problem';
import { MunicipalityOption, StateOption } from '../../core/models/location.models';
import { ErrorMessageService } from '../../core/services/error-message.service';
import { LocationService } from '../../core/services/location.service';
import { ToastService } from '../../core/services/toast.service';
import { FieldError } from '../forms/field-error';
import { AddressGroup } from './address-group';

function normalize(text: string): string {
  return text.normalize('NFD').replace(/[̀-ͯ]/g, '').toLowerCase().trim();
}

@Component({
  selector: 'app-address-form',
  imports: [ReactiveFormsModule, TranslatePipe, FieldError],
  changeDetection: ChangeDetectionStrategy.Default,
  template: `
    <div class="grid grid-cols-1 gap-4 sm:grid-cols-6" [formGroup]="group()">
      <div class="sm:col-span-2">
        <label class="label" for="postalCode">{{ 'address.postalCode' | translate }}</label>
        <div class="flex gap-2">
          <input id="postalCode" class="input" formControlName="postalCode" inputmode="numeric" placeholder="00000-000" />
          <button type="button" class="btn btn-secondary" [disabled]="lookingUp()" (click)="lookup()">
            {{ 'address.lookup' | translate }}
          </button>
        </div>
        <app-field-error [control]="group().controls.postalCode" />
      </div>

      <div class="sm:col-span-4">
        <label class="label" for="street">{{ 'address.street' | translate }}</label>
        <input id="street" class="input" formControlName="street" />
        <app-field-error [control]="group().controls.street" />
      </div>

      <div class="sm:col-span-2">
        <label class="label" for="number">{{ 'address.number' | translate }}</label>
        <input id="number" class="input" formControlName="number" />
        <app-field-error [control]="group().controls.number" />
      </div>

      <div class="sm:col-span-4">
        <label class="label" for="complement">{{ 'address.complement' | translate }}</label>
        <input id="complement" class="input" formControlName="complement" />
      </div>

      <div class="sm:col-span-3">
        <label class="label" for="neighborhood">{{ 'address.neighborhood' | translate }}</label>
        <input id="neighborhood" class="input" formControlName="neighborhood" />
        <app-field-error [control]="group().controls.neighborhood" />
      </div>

      <div class="sm:col-span-3">
        <label class="label" for="state">{{ 'address.state' | translate }}</label>
        <select id="state" class="input" [value]="group().controls.state.value" (change)="onStateChange($event)">
          <option value="">{{ 'address.select' | translate }}</option>
          @for (state of states(); track state.code) {
            <option [value]="state.acronym" [selected]="state.acronym === group().controls.state.value">{{ state.name }}</option>
          }
        </select>
        <app-field-error [control]="group().controls.state" />
      </div>

      <div class="sm:col-span-4">
        <label class="label" for="city">{{ 'address.city' | translate }}</label>
        <select id="city" class="input" [value]="group().controls.city.value" (change)="onCityChange($event)">
          <option value="">{{ 'address.select' | translate }}</option>
          @for (municipality of municipalities(); track municipality.code) {
            <option [value]="municipality.name" [selected]="municipality.name === group().controls.city.value">
              {{ municipality.name }}
            </option>
          }
        </select>
        <app-field-error [control]="group().controls.city" />
      </div>

      <div class="sm:col-span-2">
        <label class="label" for="country">{{ 'address.country' | translate }}</label>
        <input id="country" class="input" formControlName="country" maxlength="2" />
        <app-field-error [control]="group().controls.country" />
      </div>
    </div>
  `
})
export class AddressForm {
  private readonly location = inject(LocationService);
  private readonly toast = inject(ToastService);
  private readonly errors = inject(ErrorMessageService);
  private readonly destroyRef = inject(DestroyRef);

  readonly group = input.required<AddressGroup>();

  protected readonly states = signal<StateOption[]>([]);
  protected readonly municipalities = signal<MunicipalityOption[]>([]);
  protected readonly lookingUp = signal(false);

  constructor() {
    this.location
      .states()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (states) => {
          this.states.set(states);
          const current = this.group().controls.state.value;
          if (current) {
            this.loadMunicipalities(current);
          }
        },
        error: () => this.states.set([])
      });
  }

  protected onStateChange(event: Event): void {
    const acronym = (event.target as HTMLSelectElement).value;
    const state = this.states().find((item) => item.acronym === acronym);
    const controls = this.group().controls;
    controls.state.setValue(acronym);
    controls.state.markAsTouched();
    controls.ibgeStateCode.setValue(state?.code ?? '');
    controls.city.setValue('');
    controls.ibgeMunicipalityCode.setValue('');
    this.municipalities.set([]);
    if (acronym) {
      this.loadMunicipalities(acronym);
    }
  }

  protected onCityChange(event: Event): void {
    const name = (event.target as HTMLSelectElement).value;
    const municipality = this.municipalities().find((item) => item.name === name);
    const controls = this.group().controls;
    controls.city.setValue(name);
    controls.city.markAsTouched();
    controls.ibgeMunicipalityCode.setValue(municipality?.code ?? '');
  }

  protected lookup(): void {
    const controls = this.group().controls;
    controls.postalCode.markAsTouched();
    if (controls.postalCode.invalid) {
      return;
    }

    this.lookingUp.set(true);
    this.location
      .postalCode(controls.postalCode.value)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (address) => {
          this.lookingUp.set(false);
          controls.street.setValue(address.street);
          controls.neighborhood.setValue(address.neighborhood);
          controls.state.setValue(address.state);
          controls.country.setValue(address.country || 'BR');
          controls.latitude.setValue(address.latitude);
          controls.longitude.setValue(address.longitude);
          controls.ibgeStateCode.setValue(this.states().find((item) => item.acronym === address.state)?.code ?? '');
          this.loadMunicipalities(address.state, address.city);
        },
        error: (error: unknown) => {
          this.lookingUp.set(false);
          this.toast.error(this.errors.messageFor(toApiProblem(error)));
        }
      });
  }

  private loadMunicipalities(stateAcronym: string, cityToSelect?: string): void {
    this.location
      .municipalities(stateAcronym)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (municipalities) => {
          this.municipalities.set(municipalities);
          if (!cityToSelect) {
            return;
          }

          const match = municipalities.find((item) => normalize(item.name) === normalize(cityToSelect));
          const controls = this.group().controls;
          controls.city.setValue(match?.name ?? cityToSelect);
          controls.ibgeMunicipalityCode.setValue(match?.code ?? '');
        },
        error: () => this.municipalities.set([])
      });
  }
}
