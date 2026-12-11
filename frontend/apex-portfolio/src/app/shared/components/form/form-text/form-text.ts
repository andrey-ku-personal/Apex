import { ChangeDetectionStrategy, Component, forwardRef, input } from '@angular/core';
import { NG_VALUE_ACCESSOR, ReactiveFormsModule } from '@angular/forms';
import { TuiInput } from '@taiga-ui/core';
import { FormControlAbstract } from '../abstract/form-control.abstract';
import { FormError } from '../form-error/form-error';

@Component({
  selector: 'app-form-text',
  imports: [ReactiveFormsModule, TuiInput, FormError],
  providers: [
    {
      provide: NG_VALUE_ACCESSOR,
      useExisting: forwardRef(() => FormText),
      multi: true,
    },
  ],
  templateUrl: './form-text.html',
  styleUrl: './form-text.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class FormText extends FormControlAbstract<string> {
  public readonly label = input<string>('');
  public readonly placeholder = input<string>('');
  public readonly maxlength = input<number | null>(null);
  public readonly required = input(false);
}
