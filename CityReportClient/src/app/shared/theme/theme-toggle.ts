import { ChangeDetectionStrategy, Component, inject } from '@angular/core';
import { ThemeService } from '../../core/services/theme.service';
import { AppIcon } from '../icon/app-icon';

@Component({
  selector: 'app-theme-toggle',
  imports: [AppIcon],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <button type="button" class="btn btn-secondary !px-2" (click)="theme.toggle()" aria-label="Toggle theme">
      <app-icon [name]="theme.theme() === 'dark' ? 'sun' : 'moon'" />
    </button>
  `
})
export class ThemeToggle {
  protected readonly theme = inject(ThemeService);
}
