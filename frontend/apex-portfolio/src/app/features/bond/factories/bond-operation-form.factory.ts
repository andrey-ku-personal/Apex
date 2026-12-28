import { inject, Injectable } from '@angular/core';
import { FormControl, FormGroup, NonNullableFormBuilder, Validators } from '@angular/forms';
import { OperationType } from '../../../shared/enums/operation-type';

function todayIso(): string {
  const now = new Date();
  const month = (now.getMonth() + 1).toString().padStart(2, '0');
  const day = now.getDate().toString().padStart(2, '0');

  return `${now.getFullYear()}-${month}-${day}`;
}

export type OperationFormGroup = FormGroup<{
  type: FormControl<OperationType>;
  date: FormControl<string | null>;
  price: FormControl<number | null>;
  count: FormControl<number | null>;
  commission: FormControl<number | null>;
}>;

@Injectable({ providedIn: 'root' })
export class OperationFormFactory {
  private readonly fb = inject(NonNullableFormBuilder);

  public createForm(): OperationFormGroup {
    return this.fb.group({
      type: this.fb.control(OperationType.Buy, [Validators.required]),
      date: this.fb.control<string | null>(todayIso(), [
        Validators.required,
        (control) => (control.value && control.value > todayIso() ? { server: 'Date must not be in the future' } : null),
      ]),
      price: this.fb.control<number | null>(null, [Validators.required, Validators.min(0.01)]),
      count: this.fb.control<number | null>(null, [Validators.required, Validators.min(1)]),
      commission: this.fb.control<number | null>(0, [Validators.min(0)]),
    });
  }
}
