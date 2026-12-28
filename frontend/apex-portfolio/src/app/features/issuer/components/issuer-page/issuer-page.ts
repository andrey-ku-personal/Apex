import { ChangeDetectionStrategy, Component, DestroyRef, inject, OnInit, signal } from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { Router } from '@angular/router';
import { TitlePage } from '../../../../shared/components/title/title-page/title-page';
import { TuiButton } from '@taiga-ui/core';
import { FilterSearch } from '../../../../shared/components/filter/filter-search/filter-search';
import { MetadataFilterSelect } from '../../../../shared/components/filter/metadata-filter-select/metadata-filter-select';
import { MetadataType } from '../../../../shared/enums/metadata-type';
import { PaginatedResult } from '../../../../shared/components/filter/models/paginated-result.model';
import { ToastService } from '../../../../core/toast.service';
import { IssuerModel } from '../../models/issuer.model';
import { IssuerListFilter } from '../../interfaces/issuer-list.filter';
import { IssuerApiService } from '../../services/issuer-api.service';
import { IssuerListTable } from '../issuer-list-table/issuer-list-table';

@Component({
  imports: [TitlePage, TuiButton, FilterSearch, MetadataFilterSelect, IssuerListTable],
  providers: [IssuerApiService],
  selector: 'app-issuer-page',
  styleUrl: './issuer-page.scss',
  templateUrl: './issuer-page.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class IssuerPage implements OnInit {
  private readonly router = inject(Router);
  private readonly apiService = inject(IssuerApiService);
  private readonly destroyRef = inject(DestroyRef);
  private readonly toast = inject(ToastService);

  protected readonly result = signal<PaginatedResult<IssuerModel>>({ totalCount: 0, data: [] });
  protected readonly loading = signal(false);
  protected readonly filter = signal<IssuerListFilter>({ pageNumber: 0, pageSize: 0, isAscending: true });

  protected readonly metadataType = MetadataType;

  ngOnInit(): void {
    this.load();
  }

  protected openCreate(): void {
    void this.router.navigate(['/issuer', 'create']);
  }

  protected onEdit(row: IssuerModel): void {
    void this.router.navigate(['/issuer', 'edit', row.id]);
  }

  protected onSearch(value: string): void {
    this.filter.update((filter) => ({ ...filter, freeText: value || undefined }));
    this.load();
  }

  protected onChangeFilter(field: 'sectorId' | 'riskRatingId', value: string | number | null): void {
    this.filter.update((filter) => ({ ...filter, [field]: value ? Number(value) : null }));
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
          this.toast.showError('Issuers', 'Failed to load the list');
        },
        complete: () => this.loading.set(false),
      });
  }

  protected onDelete(row: IssuerModel): void {
    this.loading.set(true);

    this.apiService.delete(row.id)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => this.toast.showSuccess('Issuers', 'Record deleted'),
        error: (response: HttpErrorResponse) => {
          this.toast.showError('Issuers', response.error?.errors?.[0] ?? 'Failed to delete the record');
          this.load();
        },
        complete: () => this.load(),
      });
  }
}
