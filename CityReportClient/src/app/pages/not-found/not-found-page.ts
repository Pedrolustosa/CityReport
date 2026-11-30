import { ChangeDetectionStrategy, Component } from '@angular/core';
import { RouterLink } from '@angular/router';
import { TranslatePipe } from '@ngx-translate/core';

@Component({
  selector: 'app-not-found-page',
  imports: [RouterLink, TranslatePipe],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <div class="flex min-h-screen flex-col items-center justify-center gap-3 text-center">
      <h1 class="text-5xl font-bold text-brand-600">404</h1>
      <p class="text-slate-500">{{ 'common.notFound' | translate }}</p>
      <a routerLink="/" class="btn btn-primary">{{ 'common.backHome' | translate }}</a>
    </div>
  `
})
export class NotFoundPage {}
