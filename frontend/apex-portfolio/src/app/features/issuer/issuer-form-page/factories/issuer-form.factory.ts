import { inject, Injectable } from '@angular/core';
import { FormControl, FormGroup, NonNullableFormBuilder, Validators } from '@angular/forms';

export type IssuerFormGroup = FormGroup<{
  id: FormControl<number>;
  name: FormControl<string>;
  sectorId: FormControl<number | null>;
  ratingId: FormControl<number | null>;
}>;

@Injectable({ providedIn: 'root' })
export class IssuerFormFactory {
  private readonly fb = inject(NonNullableFormBuilder);

  public createForm(): IssuerFormGroup {
    return this.fb.group({
      id: [0],
      name: ['', [Validators.required, Validators.maxLength(128)]],
      sectorId: this.fb.control<number | null>(null),
      ratingId: this.fb.control<number | null>(null),
    });
  }
}
