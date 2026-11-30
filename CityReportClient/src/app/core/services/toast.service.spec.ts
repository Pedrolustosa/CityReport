import { vi } from 'vitest';
import { ToastService } from './toast.service';

describe('ToastService', () => {
  beforeEach(() => vi.useFakeTimers());
  afterEach(() => vi.useRealTimers());

  it('queues a toast and removes it after the timeout', () => {
    const service = new ToastService();

    service.success('Saved');
    expect(service.toasts()).toHaveLength(1);
    expect(service.toasts()[0].kind).toBe('success');

    vi.advanceTimersByTime(5000);
    expect(service.toasts()).toHaveLength(0);
  });

  it('dismisses only the requested toast', () => {
    const service = new ToastService();
    service.error('First');
    service.info('Second');

    service.dismiss(service.toasts()[0].id);

    expect(service.toasts().map((toast) => toast.message)).toEqual(['Second']);
  });
});
