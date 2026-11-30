import { AbstractControl, ValidationErrors } from '@angular/forms';
import { parsePhoneNumberFromString } from 'libphonenumber-js';

export function passwordStrength(control: AbstractControl): ValidationErrors | null {
  const value = String(control.value ?? '');
  if (!value) {
    return null;
  }

  if (value.length < 8) {
    return { password_too_short: true };
  }

  if (!/[A-Z]/.test(value)) {
    return { password_requires_upper: true };
  }

  if (!/[a-z]/.test(value)) {
    return { password_requires_lower: true };
  }

  if (!/\d/.test(value)) {
    return { password_requires_digit: true };
  }

  if (!/[^A-Za-z0-9]/.test(value)) {
    return { password_requires_symbol: true };
  }

  return null;
}

export function phoneNumber(control: AbstractControl): ValidationErrors | null {
  const value = String(control.value ?? '');
  if (!value) {
    return null;
  }

  return parsePhoneNumberFromString(value)?.isValid() ? null : { invalid_format: true };
}

export function matchesField(otherField: string) {
  return (control: AbstractControl): ValidationErrors | null => {
    const other = control.parent?.get(otherField);
    return other && control.value !== other.value ? { password_mismatch: true } : null;
  };
}

export function mustBeTrue(control: AbstractControl): ValidationErrors | null {
  return control.value === true ? null : { must_accept: true };
}

export function notFuture(control: AbstractControl): ValidationErrors | null {
  const value = String(control.value ?? '');
  if (!value) {
    return null;
  }

  return new Date(value).getTime() > Date.now() ? { out_of_range: true } : null;
}
