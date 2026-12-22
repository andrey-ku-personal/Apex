import { ChangeDetectionStrategy, Component, DestroyRef, inject, INJECTOR, OnInit, signal } from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { TitlePage } from '../../../shared/components/title/title-page/title-page';
import { PolymorpheusComponent } from '@taiga-ui/polymorpheus';
import { TuiButton, TuiDialogService } from '@taiga-ui/core';
import { FilterSearch } from '../../../shared/components/filter/filter-search/filter-search';
import { FilterSelect } from '../../../shared/components/filter/filter-select/filter-select';
import { editDialogInjector } from '../../../shared/components/form/edit-id';
import { MetadataForm } from './components/metadata-form/metadata-form';
import { MetadataListTable } from './components/metadata-list-table/metadata-list-table';
import { MetadataListModel } from '../../../shared/models/metadata-list.models';
import { MetadataListFilter } from '../../../shared/models/metadata-list.filter';
import { PaginatedResult } from '../../../shared/components/filter/models/paginated-result.model';
import { METADATA_TYPE_OPTIONS, MetadataType } from '../../../shared/enums/metadata-type';
import { OptionModel } from '../../../shared/models/option.model';
import { MetadataApiService } from './services/metadata-api.service';
import { ToastService } from '../../../core/toast.service';

@Component({
  imports: [TitlePage, TuiButton, FilterSearch, FilterSelect, MetadataListTable],
  providers: [MetadataApiService],
  selector: 'app-metadata-page',
  styleUrl: './metadata-page.scss',
  templateUrl: './metadata-page.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class MetadataPage implements OnInit {
  private readonly dialogs = inject(TuiDialogService);
  private readonly injector = inject(INJECTOR);
  private readonly api = inject(MetadataApiService);
  private readonly destroyRef = inject(DestroyRef);
  private readonly toast = inject(ToastService);

  protected readonly result = signal<PaginatedResult<MetadataListModel>>({ totalCount: 0, data: [] });
  protected readonly loading = signal(false);
  protected readonly filter = signal<MetadataListFilter>({ pageNumber: 0, pageSize: 0, isAscending: true });

  protected readonly typeOptions: OptionModel[] = [{ value: '', label: 'All types' }, ...METADATA_TYPE_OPTIONS];

  ngOnInit(): void {
    this.load();
  }

  protected openCreate(): void {
    this.dialogs
      .open(new PolymorpheusComponent(MetadataForm, this.injector), {
        size: 'm'
      })
      .subscribe(() => {
        this.toast.showSuccess('Metadata', 'Record saved');
        this.load();
      });
  }

  protected onEdit(row: MetadataListModel): void {
    this.dialogs
      .open(new PolymorpheusComponent(MetadataForm, editDialogInjector(row.id, this.injector)), {
        size: 'm'
      })
      .subscribe(() => {
        this.toast.showSuccess('Metadata', 'Record saved');
        this.load();
      });
  }

  protected onSearch(value: string): void {
    this.filter.update((filter) => ({ ...filter, freeText: value || undefined }));
    this.load();
  }

  protected onChangeType(value: string | number | null): void {
    this.filter.update((filter) => ({ ...filter, type: value ? (value as MetadataType) : null }));
    this.load();
  }

  private load(): void {
    this.loading.set(true);

    this.api.getList(this.filter())
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (result) => this.result.set({ totalCount: result.totalCount, data: result.data }),
        error: () => {
          this.loading.set(false);
          this.toast.showError('Metadata', 'Failed to load the list');
        },
        complete: () => this.loading.set(false),
      });
  }

  protected onReorder(reordered: MetadataListModel[]): void {
    this.result.update((result) => ({ ...result, data: reordered }));

    this.api.reorder({ metadataList: reordered })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        error: () => {
          this.toast.showError('Metadata', 'Failed to save the order');
          this.load();
        },
      });
  }

  protected onDelete(row: MetadataListModel): void {
    this.loading.set(true);

    this.api.delete(row.id)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => this.toast.showSuccess('Metadata', 'Record deleted'),
        error: (response: HttpErrorResponse) => {
          this.toast.showError('Metadata', response.error?.errors?.[0] ?? 'Failed to delete the record');
          this.load();
        },
        complete: () => this.load(),
      });
  }
}
