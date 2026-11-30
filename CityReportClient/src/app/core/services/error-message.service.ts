import { Injectable, inject } from '@angular/core';
import { TranslateService } from '@ngx-translate/core';
import { ApiProblem } from '../models/api-problem';

@Injectable({ providedIn: 'root' })
export class ErrorMessageService {
  private readonly translate = inject(TranslateService);

  messageFor(problem: ApiProblem): string {
    const key = `errors.${problem.code}`;
    const params = { seconds: problem.retryAfterSeconds ?? 0 };
    const text = this.translate.instant(key, params);
    return text === key ? this.translate.instant('errors.unknown') : text;
  }

  validationMessage(code: string): string {
    const key = `validation.${code}`;
    const text = this.translate.instant(key);
    return text === key ? this.translate.instant('validation.invalid_format') : text;
  }
}
