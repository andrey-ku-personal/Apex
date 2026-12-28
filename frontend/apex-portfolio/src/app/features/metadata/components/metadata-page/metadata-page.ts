import { ChangeDetectionStrategy, Component, computed, DestroyRef, INJECTOR, inject, Injector, OnInit, signal } from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { PolymorpheusComponent } from '@taiga-ui/polymorpheus';
import { TuiDialogService, TuiLoader } from '@taiga-ui/core';
import { METADATA_TYPE, MetadataForm } from '../metadata-form/metadata-form';
import { MetadataTypeCard } from '../metadata-type-card/metadata-type-card';
import { MetadataApiService } from '../../services/metadata-api.service';
import { METADATA_TYPE_OPTIONS, MetadataType } from '../../../../shared/enums/metadata-type';
import { MetadataListModel } from '../../../../shared/models/metadata-list.models';
import { FilterSearch } from '../../../../shared/components/filter/filter-search/filter-search';
import { TitlePage } from '../../../../shared/components/title/title-page/title-page';
import { ToastService } from '../../../../core/toast.service';
import { PaginatedResult } from '../../../../shared/components/filter/models/paginated-result.model';
import { MetadataListFilter } from '../../../../shared/models/metadata-list.filter';
import { editDialogInjector } from '../../../../shared/injectors/edit-id';

interface MetadataTypeGroup {
  type: MetadataType;
  label: string;
  rows: MetadataListModel[];
}

@Component({
  imports: [TitlePage, FilterSearch, MetadataTypeCard, TuiLoader],
  providers: [MetadataApiService],
  selector: 'app-metadata-page',
  styleUrl: './metadata-page.scss',
  templateUrl: './metadata-page.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class MetadataPage implements OnInit {
  private readonly dialogs = inject(TuiDialogService);
  private readonly injector = inject(INJECTOR);
  private readonly api = inject(MetadataApiService);
  private readonly destroyRef = inject(DestroyRef);
  private readonly toast = inject(ToastService);

  protected readonly result = signal<PaginatedResult<MetadataListModel>>({ totalCount: 0, data: [] });
  protected readonly loading = signal(false);
  protected readonly search = signal('');

  protected readonly groups = computed<MetadataTypeGroup[]>(() => {
    const byType = new Map<MetadataType, MetadataListModel[]>();

    for (const row of this.result().data) {
      byType.set(row.type, [...(byType.get(row.type) ?? []), row]);
    }

    return METADATA_TYPE_OPTIONS.map((option) => ({
      type: option.value as MetadataType,
      label: option.label,
      rows: byType.get(option.value as MetadataType) ?? [],
    }));
  });

  protected readonly cards = computed(() => {
    const query = this.search().trim().toLowerCase();

    if (!query) {
      return this.groups();
    }

    return this.groups()
      .map((group) => ({ ...group, rows: group.rows.filter((row) => row.name.toLowerCase().includes(query)) }))
      .filter((group) => group.rows.length > 0);
  });

  protected readonly totalLabel = computed(() => {
    const total = this.result().data.length;
    const visible = this.cards().reduce((sum, card) => sum + card.rows.length, 0);

    return visible === total ? `${total} records` : `${visible} of ${total} records`;
  });

  ngOnInit(): void {
    this.load();
  }

  protected openCreate(type: MetadataType): void {
    const injector = Injector.create({
      parent: this.injector,
      providers: [{ provide: METADATA_TYPE, useValue: type }],
    });

    this.dialogs
      .open(new PolymorpheusComponent(MetadataForm, injector), {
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
    this.search.set(value);
  }

  protected onReorder(type: MetadataType, reordered: MetadataListModel[]): void {
    const group = this.groups().find((group) => group.type === type);

    if (!group) {
      return;
    }

    const reorderedIds = new Set(reordered.map((row) => row.id));
    let next = 0;
    const merged = group.rows.map((row) => (reorderedIds.has(row.id) ? reordered[next++] : row));

    this.result.update((result) => ({
      ...result,
      data: result.data.filter((row) => row.type !== type).concat(merged),
    }));

    this.api.reorder({ metadataList: merged })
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

  private load(): void {
    this.loading.set(true);

    const filter: MetadataListFilter = { pageNumber: 0, pageSize: 0, isAscending: true };

    this.api.getList(filter)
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
}
