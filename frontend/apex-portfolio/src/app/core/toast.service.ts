import { inject, Injectable } from '@angular/core';
import { TuiNotificationService } from '@taiga-ui/core';

@Injectable({ providedIn: 'root' })
export class ToastService {
  private readonly notifications = inject(TuiNotificationService);

  showSuccess(summary: string, detail: string): void {
    this.show(summary, detail, 'positive');
  }

  showInfo(summary: string, detail: string): void {
    this.show(summary, detail, 'info');
  }

  showWarn(summary: string, detail: string): void {
    this.show(summary, detail, 'warning');
  }

  showError(summary: string, detail: string): void {
    this.show(summary, detail, 'negative');
  }

  private show(summary: string, detail: string, appearance: 'positive' | 'info' | 'warning' | 'negative'): void {
    this.notifications
      .open(detail, {
        label: summary,
        appearance,
        autoClose: appearance === 'negative' ? 0 : 3000,
      })
      .subscribe();
  }
}
