import { HttpErrorResponse } from '@angular/common/http';
import { toApiProblem } from './api-problem';

describe('toApiProblem', () => {
  it('maps a ProblemDetails body', () => {
    const error = new HttpErrorResponse({
      status: 429,
      error: { code: 'too_many_requests', retryAfterSeconds: 42, errors: { email: ['required'] } }
    });

    expect(toApiProblem(error)).toEqual({
      status: 429,
      code: 'too_many_requests',
      errors: { email: ['required'] },
      retryAfterSeconds: 42
    });
  });

  it('treats status 0 as a network error', () => {
    expect(toApiProblem(new HttpErrorResponse({ status: 0 })).code).toBe('network_error');
  });

  it('falls back to an unknown code when the body has none', () => {
    expect(toApiProblem(new HttpErrorResponse({ status: 500, error: 'oops' })).code).toBe('unknown');
  });

  it('treats non-HTTP errors as network errors', () => {
    expect(toApiProblem(new Error('boom')).code).toBe('network_error');
  });
});
