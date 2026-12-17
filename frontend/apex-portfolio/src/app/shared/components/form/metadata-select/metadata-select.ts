import { ChangeDetectionStrategy, Component, DestroyRef, forwardRef, inject, input, OnInit, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { NG_VALUE_ACCESSOR, ReactiveFormsModule } from '@angular/forms';
import { OptionModel } from '../../../models/option.model';
import { MetadataType } from '../../../enums/metadata-type';
import { MetadataListApiService } from '../../../services/metadata-list-api.service';
import { FormControlAbstract } from '../abstract/form-control.abstract';
import { FormSelect } from '../form-select/form-select';

@Component({
  selector: 'app-metadata-select',
  imports: [ReactiveFormsModule, FormSelect],
  templateUrl: './metadata-select.html',
  styleUrl: './metadata-select.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
  providers: [
    {
      provide: NG_VALUE_ACCESSOR,
      useExisting: forwardRef(() => MetadataSelect),
      multi: true,
    },
  ],
})
export class MetadataSelect extends FormControlAbstract<string> implements OnInit {
  private readonly api = inject(MetadataListApiService);
  private readonly destroyRef = inject(DestroyRef);

  public readonly type = input.required<MetadataType>();
  public readonly label = input<string>('');
  public readonly placeholder = input<string>('');
  public readonly required = input(false);
  public readonly cleaner = input(false);

  protected readonly options = signal<OptionModel[]>([]);

  override ngOnInit(): void {
    super.ngOnInit();

    this.api.getList({ pageNumber: 0, pageSize: 0, isAscending: true, type: this.type() })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe((result) => this.options.set(result.data.map((row) => ({ value: row.id, label: row.name }))));
  }
}
