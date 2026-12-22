import { DecimalPipe } from '@angular/common';
import { ChangeDetectionStrategy, Component, computed, DestroyRef, inject, OnInit, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { TitlePage } from '../../../shared/components/title/title-page/title-page';
import { PaginatedResult } from '../../../shared/components/filter/models/paginated-result.model';
import { ToastService } from '../../../core/toast.service';
import { OperationType } from '../enums/operation-type';
import { OperationListFilter } from '../interfaces/operation-list.filter';
import { OperationListViewModel } from '../models/operation.model';
import { OperationApiService } from '../services/operation-api.service';
import { OperationListTable } from './components/operation-list-table/operation-list-table';

@Component({
  imports: [TitlePage, DecimalPipe, OperationListTable],
  providers: [OperationApiService],
  selector: 'app-operation-page',
  styleUrl: './operation-page.scss',
  templateUrl: './operation-page.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class OperationPage implements OnInit {
  private readonly apiService = inject(OperationApiService);
  private readonly destroyRef = inject(DestroyRef);
  private readonly toast = inject(ToastService);

  protected readonly result = signal<PaginatedResult<OperationListViewModel>>({ totalCount: 0, data: [] });
  protected readonly loading = signal(false);

  protected readonly buys = computed(() => this.result().data.filter((row) => row.type === OperationType.Buy).length);
  protected readonly sells = computed(() => this.result().data.filter((row) => row.type === OperationType.Sell).length);
  protected readonly turnover = computed(() => this.result().data.reduce((sum, row) => sum + row.amount, 0));

  ngOnInit(): void {
    this.load();
  }

  private load(): void {
    this.loading.set(true);

    const filter: OperationListFilter = { pageNumber: 0, pageSize: 0, sortBy: 'Date', isAscending: false };

    this.apiService.getList(filter)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (result) => this.result.set({
          totalCount: result.totalCount,
          data: result.data.map((row) => ({ ...row, amount: row.count * row.price })),
        }),
        error: () => {
          this.loading.set(false);
          this.toast.showError('Operations', 'Failed to load the list');
        },
        complete: () => this.loading.set(false),
      });
  }
}
