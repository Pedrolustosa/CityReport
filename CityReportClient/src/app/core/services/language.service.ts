import { DOCUMENT } from '@angular/common';
import { Injectable, inject, signal } from '@angular/core';
import { TranslateService } from '@ngx-translate/core';

export interface LanguageOption {
  code: string;
  label: string;
}

export const SUPPORTED_LANGUAGES: LanguageOption[] = [
  { code: 'en-US', label: 'English' },
  { code: 'pt-BR', label: 'Português' },
  { code: 'es-ES', label: 'Español' }
];

export const DEFAULT_LANGUAGE = 'en-US';

const LANGUAGE_KEY = 'cityreport.language';

@Injectable({ providedIn: 'root' })
export class LanguageService {
  private readonly translate = inject(TranslateService);
  private readonly document = inject(DOCUMENT);

  readonly current = signal<string>(DEFAULT_LANGUAGE);

  initialize(): void {
    this.use(this.initialLanguage());
  }

  use(code: string): void {
    const language = SUPPORTED_LANGUAGES.some((option) => option.code === code) ? code : DEFAULT_LANGUAGE;
    this.translate.use(language);
    this.current.set(language);
    this.document.documentElement.lang = language;
    try {
      localStorage.setItem(LANGUAGE_KEY, language);
    } catch {
      return;
    }
  }

  private initialLanguage(): string {
    try {
      const stored = localStorage.getItem(LANGUAGE_KEY);
      if (stored) {
        return stored;
      }
    } catch {
      return DEFAULT_LANGUAGE;
    }

    return DEFAULT_LANGUAGE;
  }
}
