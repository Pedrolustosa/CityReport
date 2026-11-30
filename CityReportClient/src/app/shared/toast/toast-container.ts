import { ChangeDetectionStrategy, Component, inject } from '@angular/core';
import { ToastService } from '../../core/services/toast.service';
import { AppIcon } from '../icon/app-icon';

@Component({
  selector: 'app-toast-container',
  imports: [AppIcon],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <div class="pointer-events-none fixed right-4 top-4 z-[2000] flex w-80 flex-col gap-2" aria-live="polite">
      @for (toast of toasts.toasts(); track toast.id) {
        <div
          class="pointer-events-auto flex items-start gap-3 rounded-lg border p-3 text-sm shadow-lg"
          [class]="classes(toast.kind)"
          role="status"
        >
          <span class="flex-1">{{ toast.message }}</span>
          <button type="button" class="opacity-70 hover:opacity-100" (click)="toasts.dismiss(toast.id)" aria-label="Close">
            <app-icon name="close" />
          </button>
        </div>
      }
    </div>
  `
})
export class ToastContainer {
  protected readonly toasts = inject(ToastService);

  protected classes(kind: string): string {
    switch (kind) {
      case 'success':
        return 'border-green-200 bg-green-50 text-green-800 dark:border-green-900 dark:bg-green-950 dark:text-green-200';
      case 'error':
        return 'border-red-200 bg-red-50 text-red-800 dark:border-red-900 dark:bg-red-950 dark:text-red-200';
      default:
        return 'border-blue-200 bg-blue-50 text-blue-800 dark:border-blue-900 dark:bg-blue-950 dark:text-blue-200';
    }
  }
}
