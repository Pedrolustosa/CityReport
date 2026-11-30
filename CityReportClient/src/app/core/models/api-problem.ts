import { HttpErrorResponse } from '@angular/common/http';

export interface ApiProblem {
  status: number;
  code: string;
  errors: Record<string, string[]>;
  retryAfterSeconds: number | null;
}

export function toApiProblem(error: unknown): ApiProblem {
  if (!(error instanceof HttpErrorResponse)) {
    return { status: 0, code: 'network_error', errors: {}, retryAfterSeconds: null };
  }

  if (error.status === 0) {
    return { status: 0, code: 'network_error', errors: {}, retryAfterSeconds: null };
  }

  const body = (error.error ?? {}) as Partial<ApiProblem>;
  return {
    status: error.status,
    code: typeof body.code === 'string' ? body.code : 'unknown',
    errors: body.errors && typeof body.errors === 'object' ? body.errors : {},
    retryAfterSeconds: typeof body.retryAfterSeconds === 'number' ? body.retryAfterSeconds : null
  };
}
