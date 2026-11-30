import { FormControl, FormGroup } from '@angular/forms';
import { matchesField, mustBeTrue, notFuture, passwordStrength, phoneNumber } from './validators';

describe('form validators', () => {
  it.each([
    ['short1!', 'password_too_short'],
    ['alllowercase1!', 'password_requires_upper'],
    ['ALLUPPERCASE1!', 'password_requires_lower'],
    ['NoDigitsHere!', 'password_requires_digit'],
    ['NoSymbols123', 'password_requires_symbol']
  ])('passwordStrength rejects "%s" with %s', (value, code) => {
    expect(passwordStrength(new FormControl(value))).toEqual({ [code]: true });
  });

  it('passwordStrength accepts a strong password and ignores empty input', () => {
    expect(passwordStrength(new FormControl('Str0ng!Pass'))).toBeNull();
    expect(passwordStrength(new FormControl(''))).toBeNull();
  });

  it('phoneNumber accepts valid E.164 numbers and empty input', () => {
    expect(phoneNumber(new FormControl('+5581999990000'))).toBeNull();
    expect(phoneNumber(new FormControl(''))).toBeNull();
  });

  it('phoneNumber rejects invalid numbers', () => {
    expect(phoneNumber(new FormControl('+55123'))).toEqual({ invalid_format: true });
  });

  it('matchesField compares with a sibling control', () => {
    const form = new FormGroup({
      password: new FormControl('abc'),
      confirm: new FormControl('abd', matchesField('password'))
    });

    form.controls.confirm.updateValueAndValidity();
    expect(form.controls.confirm.errors).toEqual({ password_mismatch: true });

    form.controls.confirm.setValue('abc');
    expect(form.controls.confirm.errors).toBeNull();
  });

  it('mustBeTrue only accepts true', () => {
    expect(mustBeTrue(new FormControl(false))).toEqual({ must_accept: true });
    expect(mustBeTrue(new FormControl(true))).toBeNull();
  });

  it('notFuture rejects future dates', () => {
    expect(notFuture(new FormControl('2999-01-01'))).toEqual({ out_of_range: true });
    expect(notFuture(new FormControl('1990-01-01'))).toBeNull();
  });
});
