import { DatePipe, DecimalPipe } from '@angular/common';
import {
  AfterViewInit,
  ChangeDetectionStrategy,
  Component,
  DestroyRef,
  ElementRef,
  OnInit,
  inject,
  input,
  output,
  signal,
  viewChild,
} from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { TuiLoader } from '@taiga-ui/core';
import { ToastService } from '../../../../core/toast.service';
import { OperationListFilter } from '../../interfaces/operation-list.filter';
import { OperationApiService } from '../../services/operation-api.service';
import { OperationType } from '../../../../shared/enums/operation-type';
import { BondOperationListViewModel } from '../../models/bond-operation-list-view.model';

@Component({
  imports: [DatePipe, DecimalPipe, TuiLoader],
  providers: [OperationApiService],
  selector: 'app-bond-operations',
  styleUrl: './bond-operations.scss',
  templateUrl: './bond-operations.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class BondOperations implements OnInit, AfterViewInit {
  public readonly ticker = input.required<string>();
  public readonly editRow = output<BondOperationListViewModel>();

  protected readonly operationType = OperationType;
  protected readonly rows = signal<BondOperationListViewModel[]>([]);
  protected readonly loading = signal(false);
  protected readonly loadingMore = signal(false);

  private readonly apiService = inject(OperationApiService);
  private readonly destroyRef = inject(DestroyRef);
  private readonly toast = inject(ToastService);
  private readonly sentinel = viewChild.required<ElementRef<HTMLDivElement>>('sentinel');

  private readonly pageSize = 100;
  private pageNumber = 0;
  private totalCount = 0;
  private observer?: IntersectionObserver;

  ngOnInit(): void {
    this.fetch(true);
  }

  ngAfterViewInit(): void {
    this.observer = new IntersectionObserver(() => this.fetch(false));
    this.observer.observe(this.sentinel().nativeElement);
    this.destroyRef.onDestroy(() => this.observer?.disconnect());
  }

  public refresh(): void {
    this.totalCount = 0;
    this.rows.set([]);
    this.fetch(true);
  }

  protected onRowClick(row: BondOperationListViewModel): void {
    this.editRow.emit(row);
  }

  private fetch(initial: boolean): void {
    if (!initial && (this.loading() || this.loadingMore() || !this.hasMore())) {
      return;
    }

    const state = initial ? this.loading : this.loadingMore;
    this.pageNumber = initial ? 0 : this.pageNumber + 1;
    state.set(true);

    this.apiService
      .getList(this.buildFilter())
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (result) => {
          this.totalCount = result.totalCount;
          this.rows.update((rows) => [
            ...rows,
            ...result.data.map((row) => ({ ...row, amount: row.count * row.price })),
          ]);
        },
        error: () => {
          if (!initial) {
            this.pageNumber -= 1;
          }
          state.set(false);
          this.toast.showError('Operations', 'Failed to load the list');
        },
        complete: () => {
          state.set(false);
          this.checkSentinel();
        },
      });
  }

  private hasMore(): boolean {
    return this.rows().length < this.totalCount;
  }

  private buildFilter(): OperationListFilter {
    return {
      pageNumber: this.pageNumber,
      pageSize: this.pageSize,
      sortBy: 'Date',
      isAscending: false,
      bondTicker: this.ticker(),
    };
  }

  private checkSentinel(): void {
    const element = this.sentinel().nativeElement;
    if (element.getBoundingClientRect().top <= window.innerHeight) {
      this.fetch(false);
    }
  }
}
