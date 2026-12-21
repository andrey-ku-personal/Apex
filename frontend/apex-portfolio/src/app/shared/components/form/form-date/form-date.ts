import { ChangeDetectionStrategy, Component, DestroyRef, forwardRef, inject, input, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormControl, NG_VALUE_ACCESSOR, ReactiveFormsModule } from '@angular/forms';
import { TuiDay } from '@taiga-ui/cdk';
import { TuiInputDate } from '@taiga-ui/kit';
import { FormControlAbstract } from '../abstract/form-control.abstract';
import { FormError } from '../form-error/form-error';

function parseDay(value: string | null): TuiDay | null {
  if (!value) {
    return null;
  }

  const [year, month, day] = value.split('-').map(Number);

  return year ? new TuiDay(year, month - 1, day) : null;
}

function toIsoDay(value: TuiDay | null): string | null {
  if (!value) {
    return null;
  }

  const year = value.year.toString().padStart(4, '0');
  const month = (value.month + 1).toString().padStart(2, '0');
  const day = value.day.toString().padStart(2, '0');

  return `${year}-${month}-${day}`;
}

@Component({
  selector: 'app-form-date',
  imports: [ReactiveFormsModule, TuiInputDate, FormError],
  providers: [
    {
      provide: NG_VALUE_ACCESSOR,
      useExisting: forwardRef(() => FormDate),
      multi: true,
    },
  ],
  templateUrl: './form-date.html',
  styleUrl: './form-date.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class FormDate extends FormControlAbstract<string | null> implements OnInit {
  public readonly label = input('');
  public readonly required = input(false);

  protected readonly dayControl = new FormControl<TuiDay | null>(null);

  private readonly destroyRef = inject(DestroyRef);

  override ngOnInit(): void {
    super.ngOnInit();

    this.dayControl.valueChanges
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe((day) => {
        this.onTouch();
        this.onChange(toIsoDay(day));
      });
  }

  override writeValue(value: string | null): void {
    this.dayControl.setValue(parseDay(value), { emitEvent: false });
  }

  override setDisabledState(isDisabled: boolean): void {
    if (isDisabled) {
      this.dayControl.disable({ emitEvent: false });
      return;
    }

    this.dayControl.enable({ emitEvent: false });
  }
}
