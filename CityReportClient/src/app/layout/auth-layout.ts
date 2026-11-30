import { ChangeDetectionStrategy, Component } from '@angular/core';
import { TranslatePipe } from '@ngx-translate/core';
import { LanguageSelect } from '../shared/language/language-select';
import { ThemeToggle } from '../shared/theme/theme-toggle';

@Component({
  selector: 'app-auth-layout',
  imports: [TranslatePipe, LanguageSelect, ThemeToggle],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <div class="flex min-h-screen flex-col items-center justify-center px-4 py-10">
      <div class="absolute right-4 top-4 flex items-center gap-2">
        <app-language-select />
        <app-theme-toggle />
      </div>
      <div class="mb-6 text-center">
        <h1 class="text-2xl font-bold text-brand-600">CityReport</h1>
        <p class="text-sm text-slate-500">{{ 'app.tagline' | translate }}</p>
      </div>
      <div class="card w-full max-w-md">
        <ng-content />
      </div>
    </div>
  `
})
export class AuthLayout {}
