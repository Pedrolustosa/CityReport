import { ChangeDetectionStrategy, Component, inject, input } from '@angular/core';
import { AbstractControl } from '@angular/forms';
import { ErrorMessageService } from '../../core/services/error-message.service';

const BUILT_IN_CODES: Record<string, string> = {
  required: 'required',
  email: 'invalid_email',
  minlength: 'too_short',
  maxlength: 'too_long',
  pattern: 'invalid_format'
};

@Component({
  selector: 'app-field-error',
  changeDetection: ChangeDetectionStrategy.Default,
  template: `
    @if (message(); as text) {
      <p class="mt-1 text-xs text-red-600 dark:text-red-400">{{ text }}</p>
    }
  `
})
export class FieldError {
  private readonly messages = inject(ErrorMessageService);

  readonly control = input.required<AbstractControl>();

  protected message(): string | null {
    const control = this.control();
    if (!control.errors || !(control.touched || control.dirty)) {
      return null;
    }

    const [key, value] = Object.entries(control.errors)[0];
    const code = key === 'server' ? String(value) : (BUILT_IN_CODES[key] ?? key);
    return this.messages.validationMessage(code);
  }
}
