import { FormControl, FormGroup } from '@angular/forms';
import { applyServerErrors } from './server-errors';

describe('applyServerErrors', () => {
  const problem = (errors: Record<string, string[]>) => ({ status: 400, code: 'validation_failed', errors, retryAfterSeconds: null });

  it('marks matching controls with the server code', () => {
    const form = new FormGroup({ email: new FormControl('') });

    const applied = applyServerErrors(form, problem({ email: ['invalid_email'] }));

    expect(applied).toBe(true);
    expect(form.controls.email.errors).toEqual({ server: 'invalid_email' });
    expect(form.controls.email.touched).toBe(true);
  });

  it('resolves PascalCase and nested paths', () => {
    const form = new FormGroup({ address: new FormGroup({ street: new FormControl('') }) });

    expect(applyServerErrors(form, problem({ 'Address.Street': ['required'] }))).toBe(true);
    expect(form.get('address.street')?.errors).toEqual({ server: 'required' });
  });

  it('returns false when no control matches', () => {
    expect(applyServerErrors(new FormGroup({}), problem({ unknown: ['required'] }))).toBe(false);
  });
});
