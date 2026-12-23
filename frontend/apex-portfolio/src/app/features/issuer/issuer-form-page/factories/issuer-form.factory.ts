import { inject, Injectable } from '@angular/core';
import { FormControl, FormGroup, NonNullableFormBuilder, Validators } from '@angular/forms';

export type IssuerFormGroup = FormGroup<{
  id: FormControl<number>;
  name: FormControl<string>;
  sectorId: FormControl<number | null>;
  subSectorId: FormControl<number | null>;
  riskRatingId: FormControl<number | null>;
  trustLevelId: FormControl<number | null>;
  legalFormId: FormControl<number | null>;
}>;

@Injectable({ providedIn: 'root' })
export class IssuerFormFactory {
  private readonly fb = inject(NonNullableFormBuilder);

  public createForm(): IssuerFormGroup {
    return this.fb.group({
      id: [0],
      name: ['', [Validators.required, Validators.maxLength(128)]],
      sectorId: this.fb.control<number | null>(null),
      subSectorId: this.fb.control<number | null>(null),
      riskRatingId: this.fb.control<number | null>(null),
      trustLevelId: this.fb.control<number | null>(null),
      legalFormId: this.fb.control<number | null>(null),
    });
  }
}
