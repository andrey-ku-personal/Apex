import { ChangeDetectionStrategy, Component, DestroyRef, inject, input, OnInit, output, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { OptionModel } from '../../../models/option.model';
import { MetadataType } from '../../../enums/metadata-type';
import { MetadataListApiService } from '../../../services/metadata-list-api.service';
import { FilterSelect } from '../filter-select/filter-select';

@Component({
  selector: 'app-metadata-filter-select',
  imports: [FilterSelect],
  templateUrl: './metadata-filter-select.html',
  styleUrl: './metadata-filter-select.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class MetadataFilterSelect implements OnInit {
  private readonly api = inject(MetadataListApiService);
  private readonly destroyRef = inject(DestroyRef);

  public readonly type = input.required<MetadataType>();
  public readonly placeholder = input('');
  public readonly size = input<'s' | 'm' | 'l'>('m');
  public readonly value = input<string | number | null>(null);
  public readonly valueChange = output<string | number | null>();

  protected readonly options = signal<OptionModel[]>([]);

  ngOnInit(): void {
    this.api.getList({ pageNumber: 0, pageSize: 0, isAscending: true, type: this.type() })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe((result) =>
        this.options.set([{ value: '', label: this.placeholder() }, ...result.data.map((row) => ({ value: row.id, label: row.name }))]),
      );
  }
}
