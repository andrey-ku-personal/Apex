import { ChangeDetectionStrategy, Component, computed, forwardRef, input } from '@angular/core';
import { NG_VALUE_ACCESSOR, ReactiveFormsModule } from '@angular/forms';
import { TuiDataList, TuiIcon, TuiInput } from '@taiga-ui/core';
import { TuiSelect } from '@taiga-ui/kit';
import { OptionModel } from '../../../models/option.model';
import { FormControlAbstract } from '../abstract/form-control.abstract';
import { FormError } from '../form-error/form-error';

@Component({
  selector: 'app-form-select',
  imports: [ReactiveFormsModule, TuiInput, TuiSelect, TuiDataList, TuiIcon, FormError],
  providers: [
    {
      provide: NG_VALUE_ACCESSOR,
      useExisting: forwardRef(() => FormSelect),
      multi: true,
    },
  ],
  templateUrl: './form-select.html',
  styleUrl: './form-select.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class FormSelect extends FormControlAbstract<string> {
  public readonly label = input<string>('');
  public readonly placeholder = input<string>('');
  public readonly options = input<OptionModel[]>([]);
  public readonly required = input(false);
  public readonly cleaner = input(false);

  protected readonly stringify = computed(() => {
    const labels = new Map(this.options().map((option) => [option.value, option.label]));

    return (value: string | number) => labels.get(value) ?? String(value);
  });
}
