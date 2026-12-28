import { ChangeDetectionStrategy, Component, computed, DestroyRef, inject, OnInit, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { Router } from '@angular/router';
import { TuiButton, TuiDialogService } from '@taiga-ui/core';
import { TUI_CONFIRM } from '@taiga-ui/kit';
import { TitlePage } from '../../../../shared/components/title/title-page/title-page';
import { FilterSearch } from '../../../../shared/components/filter/filter-search/filter-search';
import { FilterSelect } from '../../../../shared/components/filter/filter-select/filter-select';
import { MetadataFilterSelect } from '../../../../shared/components/filter/metadata-filter-select/metadata-filter-select';
import { IssuerFilterSelect } from '../../../../shared/components/filter/issuer-filter-select/issuer-filter-select';
import { OptionModel } from '../../../../shared/models/option.model';
import { MetadataType } from '../../../../shared/enums/metadata-type';
import { PaginatedResult } from '../../../../shared/components/filter/models/paginated-result.model';
import { ToastService } from '../../../../core/toast.service';
import { BondListFilter } from '../../interfaces/bond-list.filter';
import { BondApiService } from '../../services/bond-api.service';
import { BondListViewModel } from '../../models/bond-list-view.model';
import { BondListTable } from '../bond-list-table/bond-list-table';

type BondFilterField = 'issuerId' | 'indexCurrencyId' | 'isRefinancingLinked';

@Component({
  imports: [TitlePage, TuiButton, FilterSearch, FilterSelect, MetadataFilterSelect, IssuerFilterSelect, BondListTable],
  providers: [BondApiService],
  selector: 'app-bond-page',
  styleUrl: './bond-page.scss',
  templateUrl: './bond-page.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class BondPage implements OnInit {
  private readonly router = inject(Router);
  private readonly apiService = inject(BondApiService);
  private readonly destroyRef = inject(DestroyRef);
  private readonly toast = inject(ToastService);
  private readonly dialogs = inject(TuiDialogService);

  protected readonly result = signal<PaginatedResult<BondListViewModel>>({ totalCount: 0, data: [] });
  protected readonly loading = signal(false);
  protected readonly filter = signal<BondListFilter>({ pageNumber: 0, pageSize: 0, isAscending: true });

  protected readonly metadataType = MetadataType;

  protected readonly refinancingOptions: OptionModel[] = [
    { value: '', label: 'All' },
    { value: 'true', label: 'Linked' },
    { value: 'false', label: 'Not linked' },
  ];

  protected readonly refinancingValue = computed(() => {
    const value = this.filter().isRefinancingLinked;

    return value === null || value === undefined ? '' : String(value);
  });

  ngOnInit(): void {
    this.load();
  }

  protected openCreate(): void {
    void this.router.navigate(['/bond', 'create']);
  }

  protected onEdit(row: BondListViewModel): void {
    void this.router.navigate(['/bond', 'edit', row.ticker]);
  }

  protected onDelete(row: BondListViewModel): void {
    this.dialogs
      .open<boolean>(TUI_CONFIRM, {
        size: 's',
        data: {
          content: `Delete bond ${row.ticker} together with all its operations?`,
          yes: 'Delete',
          no: 'Cancel',
        },
      })
      .subscribe((confirmed) => {
        if (!confirmed) {
          return;
        }

        this.apiService.delete(row.ticker)
          .pipe(takeUntilDestroyed(this.destroyRef))
          .subscribe({
            next: () => {
              this.toast.showSuccess('Bonds', 'Bond deleted');
              this.load();
            },
            error: () => this.toast.showError('Bonds', 'Failed to delete the bond'),
          });
      });
  }

  protected onSearch(value: string): void {
    this.filter.update((filter) => ({ ...filter, freeText: value || undefined }));
    this.load();
  }

  protected onChangeFilter(field: BondFilterField, value: string | number | null): void {
    this.filter.update((filter) => ({
      ...filter,
      [field]: field === 'isRefinancingLinked'
        ? (value === 'true' ? true : value === 'false' ? false : null)
        : value ? Number(value) : null,
    }));
    this.load();
  }

  private load(): void {
    this.loading.set(true);

    this.apiService.getList(this.filter())
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (result) => this.result.set({ totalCount: result.totalCount, data: result.data }),
        error: () => {
          this.loading.set(false);
          this.toast.showError('Bonds', 'Failed to load the list');
        },
        complete: () => this.loading.set(false),
      });
  }
}
