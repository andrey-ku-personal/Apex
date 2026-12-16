import { ChangeDetectionStrategy, Component, forwardRef, input } from '@angular/core';
import { NG_VALUE_ACCESSOR, ReactiveFormsModule } from '@angular/forms';
import { TuiTime } from '@taiga-ui/cdk';
import { TuiInputTime } from '@taiga-ui/kit';
import { FormControlAbstract } from '../abstract/form-control.abstract';
import { FormError } from '../form-error/form-error';

@Component({
  selector: 'app-form-time',
  imports: [ReactiveFormsModule, TuiInputTime, FormError],
  providers: [
    {
      provide: NG_VALUE_ACCESSOR,
      useExisting: forwardRef(() => FormTime),
      multi: true,
    },
  ],
  templateUrl: './form-time.html',
  styleUrl: './form-time.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class FormTime extends FormControlAbstract<TuiTime | null> {
  public readonly label = input('');
  public readonly required = input(false);
}
