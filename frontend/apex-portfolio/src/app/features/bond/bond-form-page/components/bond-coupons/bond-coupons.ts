import { DatePipe, DecimalPipe } from '@angular/common';
import {
  ChangeDetectionStrategy,
  Component,
  DestroyRef,
  INJECTOR,
  OnInit,
  inject,
  input,
  signal,
} from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { TuiButton, TuiDialogService, TuiLoader } from '@taiga-ui/core';
import { PolymorpheusComponent } from '@taiga-ui/polymorpheus';
import { ToastService } from '../../../../../core/toast.service';
import { CouponListModel } from '../../../models/coupon.model';
import { CouponApiService } from '../../../services/coupon-api.service';
import { PaginatedResult } from '../../../../../shared/components/filter/models/paginated-result.model';
import { couponTickerInjector } from './coupon-ticker';
import { CouponImportDialog } from './coupon-import-dialog/coupon-import-dialog';

@Component({
  imports: [DatePipe, DecimalPipe, TuiButton, TuiLoader],
  providers: [CouponApiService],
  selector: 'app-bond-coupons',
  styleUrl: './bond-coupons.scss',
  templateUrl: './bond-coupons.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class BondCoupons implements OnInit {
  public readonly ticker = input.required<string>();

  protected readonly rows = signal<CouponListModel[]>([]);
  protected readonly loading = signal(false);

  private readonly api = inject(CouponApiService);
  private readonly destroyRef = inject(DestroyRef);
  private readonly toast = inject(ToastService);
  private readonly dialogs = inject(TuiDialogService);
  private readonly injector = inject(INJECTOR);

  ngOnInit(): void {
    this.fetch();
  }

  protected openImport(): void {
    this.dialogs
      .open<PaginatedResult<CouponListModel>>(
        new PolymorpheusComponent(CouponImportDialog, couponTickerInjector(this.ticker(), this.injector)),
        {
          size: 'm',
        },
      )
      .subscribe((result) => {
        if (result) {
          this.rows.set(result.data);
        }
      });
  }

  private fetch(): void {
    this.loading.set(true);

    this.api
      .getList({
        pageNumber: 0,
        pageSize: 0,
        sortBy: 'Date',
        isAscending: true,
        bondTicker: this.ticker(),
      })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (result) => this.rows.set(result.data),
        error: () => this.toast.showError('Coupons', 'Failed to load the calendar'),
        complete: () => this.loading.set(false),
      });
  }
}
