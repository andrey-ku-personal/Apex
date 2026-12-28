import { ChangeDetectionStrategy, Component, DestroyRef, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { TuiButton } from '@taiga-ui/core';
import type { TuiDialogContext } from '@taiga-ui/core';
import { TuiButtonLoading, TuiTextarea } from '@taiga-ui/kit';
import { injectContext } from '@taiga-ui/polymorpheus';
import { ToastService } from '../../../../core/toast.service';
import { BondCouponListModel } from '../../models/bond-coupon.model';
import { CouponApiService } from '../../services/coupon-api.service';
import { PaginatedResult } from '../../../../shared/components/filter/models/paginated-result.model';
import { COUPON_TICKER } from '../../injectors/bond-coupon-ticker.injector';

@Component({
  selector: 'app-bond-coupon-import-dialog',
  imports: [ReactiveFormsModule, TuiButton, TuiButtonLoading, TuiTextarea],
  providers: [CouponApiService],
  templateUrl: './bond-coupon-import-dialog.html',
  styleUrl: './bond-coupon-import-dialog.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class CouponImportDialog {
  private readonly api = inject(CouponApiService);
  private readonly fb = inject(NonNullableFormBuilder);
  private readonly context = injectContext<TuiDialogContext<PaginatedResult<BondCouponListModel>>>();
  private readonly destroyRef = inject(DestroyRef);
  private readonly toast = inject(ToastService);

  protected readonly ticker = inject(COUPON_TICKER);

  protected readonly form = this.fb.group({
    csv: this.fb.control('', [Validators.required]),
  });

  protected readonly submitting = signal(false);

  protected cancel(): void {
    this.context.$implicit.complete();
  }

  protected onFileSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    const file = input.files?.[0];

    if (file) {
      void file.text().then((text) => this.form.controls.csv.setValue(text));
    }

    input.value = '';
  }

  protected submit(): void {
    if (this.form.invalid || this.submitting()) {
      this.form.markAllAsTouched();
      return;
    }

    const csv = this.form.getRawValue().csv.trim();

    this.submitting.set(true);
    this.form.disable();

    this.api.import(this.ticker, csv)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (result) => {
          this.toast.showSuccess('Coupons', `Calendar imported: ${result.totalCount} rows`);
          this.context.completeWith(result);
        },
        error: () => {
          this.submitting.set(false);
          this.form.enable();
          this.toast.showError('Coupons', 'Failed to import the calendar');
        },
      });
  }
}
