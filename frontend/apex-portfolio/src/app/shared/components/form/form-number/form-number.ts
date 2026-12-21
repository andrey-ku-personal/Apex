import { ChangeDetectionStrategy, Component, forwardRef, input } from '@angular/core';
import { NG_VALUE_ACCESSOR, ReactiveFormsModule } from '@angular/forms';
import { TuiNumberFormat } from '@taiga-ui/core';
import { TuiInputNumber } from '@taiga-ui/kit';
import { FormControlAbstract } from '../abstract/form-control.abstract';
import { FormError } from '../form-error/form-error';

@Component({
  selector: 'app-form-number',
  imports: [ReactiveFormsModule, TuiNumberFormat, TuiInputNumber, FormError],
  providers: [
    {
      provide: NG_VALUE_ACCESSOR,
      useExisting: forwardRef(() => FormNumber),
      multi: true,
    },
  ],
  templateUrl: './form-number.html',
  styleUrl: './form-number.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class FormNumber extends FormControlAbstract<number | null> {
  public readonly label = input('');
  public readonly placeholder = input('');
  public readonly required = input(false);
  public readonly min = input<number | null>(null);
  public readonly max = input<number | null>(null);
  public readonly precision = input(2);
}
