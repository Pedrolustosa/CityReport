import { ChangeDetectionStrategy, Component, forwardRef, signal } from '@angular/core';
import { ControlValueAccessor, NG_VALUE_ACCESSOR } from '@angular/forms';
import { CountryCode, getCountries, getCountryCallingCode, parsePhoneNumberFromString } from 'libphonenumber-js';

interface CountryOption {
  code: CountryCode;
  callingCode: string;
  name: string;
}

function buildCountries(): CountryOption[] {
  const names = typeof Intl.DisplayNames === 'function' ? new Intl.DisplayNames(['en'], { type: 'region' }) : null;
  return getCountries()
    .map((code) => ({ code, callingCode: getCountryCallingCode(code), name: names?.of(code) ?? code }))
    .sort((a, b) => a.name.localeCompare(b.name));
}

@Component({
  selector: 'app-phone-input',
  changeDetection: ChangeDetectionStrategy.OnPush,
  providers: [{ provide: NG_VALUE_ACCESSOR, useExisting: forwardRef(() => PhoneInput), multi: true }],
  template: `
    <div class="flex gap-2">
      <div class="flex w-40 shrink-0 items-center gap-2 rounded-lg border border-slate-300 bg-white px-2 dark:border-slate-700 dark:bg-slate-900">
        <span
          class="inline-block h-4 w-6 shrink-0 rounded-sm bg-cover bg-center"
          [style.background-image]="'url(/flags/' + country().toLowerCase() + '.svg)'"
        ></span>
        <select
          class="w-full bg-transparent py-2 text-sm focus:outline-none"
          [disabled]="disabled()"
          (change)="onCountryChange($event)"
          aria-label="Country calling code"
        >
          @for (option of countries; track option.code) {
            <option [value]="option.code" [selected]="option.code === country()">{{ option.code }} +{{ option.callingCode }}</option>
          }
        </select>
      </div>
      <input
        class="input"
        type="tel"
        inputmode="tel"
        autocomplete="tel-national"
        [value]="national()"
        [disabled]="disabled()"
        (input)="onNationalInput($event)"
        (blur)="touched()"
      />
    </div>
  `
})
export class PhoneInput implements ControlValueAccessor {
  protected readonly countries = buildCountries();
  protected readonly country = signal<CountryCode>('BR');
  protected readonly national = signal('');
  protected readonly disabled = signal(false);

  private onChange: (value: string) => void = () => undefined;
  private onTouched: () => void = () => undefined;

  protected touched(): void {
    this.onTouched();
  }

  writeValue(value: string | null): void {
    if (!value) {
      this.national.set('');
      return;
    }

    const parsed = parsePhoneNumberFromString(value);
    if (parsed?.country) {
      this.country.set(parsed.country);
      this.national.set(parsed.nationalNumber);
    } else {
      this.national.set(value);
    }
  }

  registerOnChange(fn: (value: string) => void): void {
    this.onChange = fn;
  }

  registerOnTouched(fn: () => void): void {
    this.onTouched = fn;
  }

  setDisabledState(isDisabled: boolean): void {
    this.disabled.set(isDisabled);
  }

  protected onCountryChange(event: Event): void {
    this.country.set((event.target as HTMLSelectElement).value as CountryCode);
    this.emit();
  }

  protected onNationalInput(event: Event): void {
    this.national.set((event.target as HTMLInputElement).value);
    this.emit();
  }

  private emit(): void {
    const digits = this.national().replace(/\D/g, '');
    this.onChange(digits ? `+${getCountryCallingCode(this.country())}${digits}` : '');
  }
}
