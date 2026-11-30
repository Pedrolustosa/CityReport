import { ChangeDetectionStrategy, Component, inject } from '@angular/core';
import { LanguageService, SUPPORTED_LANGUAGES } from '../../core/services/language.service';

@Component({
  selector: 'app-language-select',
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <select
      class="rounded-lg border border-slate-300 bg-white px-2 py-1.5 text-sm dark:border-slate-700 dark:bg-slate-900"
      aria-label="Language"
      (change)="change($event)"
    >
      @for (option of languages; track option.code) {
        <option [value]="option.code" [selected]="option.code === language.current()">{{ option.label }}</option>
      }
    </select>
  `
})
export class LanguageSelect {
  protected readonly language = inject(LanguageService);
  protected readonly languages = SUPPORTED_LANGUAGES;

  protected change(event: Event): void {
    this.language.use((event.target as HTMLSelectElement).value);
  }
}
