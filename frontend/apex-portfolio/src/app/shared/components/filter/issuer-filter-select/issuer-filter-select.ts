import { ChangeDetectionStrategy, Component, DestroyRef, inject, input, OnInit, output, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { OptionModel } from '../../../models/option.model';
import { IssuerListApiService } from '../../../services/issuer-list-api.service';
import { FilterSelect } from '../filter-select/filter-select';

@Component({
  selector: 'app-issuer-filter-select',
  imports: [FilterSelect],
  templateUrl: './issuer-filter-select.html',
  styleUrl: './issuer-filter-select.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class IssuerFilterSelect implements OnInit {
  private readonly api = inject(IssuerListApiService);
  private readonly destroyRef = inject(DestroyRef);

  public readonly placeholder = input('');
  public readonly size = input<'s' | 'm' | 'l'>('m');
  public readonly value = input<string | number | null>(null);
  public readonly valueChange = output<string | number | null>();

  protected readonly options = signal<OptionModel[]>([]);

  ngOnInit(): void {
    this.api.getList({ pageNumber: 0, pageSize: 0, isAscending: true })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe((result) =>
        this.options.set([{ value: '', label: this.placeholder() }, ...result.data.map((row) => ({ value: row.id, label: row.name }))]),
      );
  }
}
