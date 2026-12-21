import { ChangeDetectionStrategy, Component, forwardRef, input } from '@angular/core';
import { NG_VALUE_ACCESSOR, ReactiveFormsModule } from '@angular/forms';
import { TuiCheckbox } from '@taiga-ui/core';
import { TuiBlock } from '@taiga-ui/kit';
import { FormControlAbstract } from '../abstract/form-control.abstract';

@Component({
  selector: 'app-form-checkbox',
  imports: [ReactiveFormsModule, TuiCheckbox, TuiBlock],
  providers: [
    {
      provide: NG_VALUE_ACCESSOR,
      useExisting: forwardRef(() => FormCheckbox),
      multi: true,
    },
  ],
  templateUrl: './form-checkbox.html',
  styleUrl: './form-checkbox.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class FormCheckbox extends FormControlAbstract<boolean | null> {
  public readonly label = input('');
  public readonly note = input('');
}
