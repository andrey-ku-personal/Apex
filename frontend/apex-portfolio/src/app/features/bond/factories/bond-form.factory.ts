import { inject, Injectable } from '@angular/core';
import { FormControl, FormGroup, NonNullableFormBuilder, Validators } from '@angular/forms';

export type BondFormGroup = FormGroup<{
  ticker: FormControl<string>;
  issuerId: FormControl<number | null>;
  currencyId: FormControl<number | null>;
  paymentFrequencyId: FormControl<number | null>;
  indexCurrencyId: FormControl<number | null>;
  indexCurrencyRate: FormControl<number | null>;
  placementDate: FormControl<string | null>;
  maturityDate: FormControl<string | null>;
  paymentDay: FormControl<number | null>;
  parPrice: FormControl<number | null>;
  rate: FormControl<number | null>;
  isRefinancingLinked: FormControl<boolean>;
}>;

@Injectable({ providedIn: 'root' })
export class BondFormFactory {
  private readonly fb = inject(NonNullableFormBuilder);

  public createForm(): BondFormGroup {
    const group = this.fb.group({
      ticker: ['', [Validators.required, Validators.maxLength(64)]],
      issuerId: this.fb.control<number | null>(null, [Validators.required]),
      currencyId: this.fb.control<number | null>(null, [Validators.required]),
      paymentFrequencyId: this.fb.control<number | null>(null, [Validators.required]),
      indexCurrencyId: this.fb.control<number | null>(null),
      indexCurrencyRate: this.fb.control<number | null>(null),
      placementDate: this.fb.control<string | null>(null, [Validators.required]),
      maturityDate: this.fb.control<string | null>(null, [Validators.required]),
      paymentDay: this.fb.control<number | null>(null, [Validators.required, Validators.min(1), Validators.max(31)]),
      parPrice: this.fb.control<number | null>(null, [Validators.required, Validators.min(0.01)]),
      rate: this.fb.control<number | null>(null, [Validators.required, Validators.min(0)]),
      isRefinancingLinked: [false],
    });

    group.controls.maturityDate.setValidators([
      Validators.required,
      () => {
        const placement = group.controls.placementDate.value;
        const maturity = group.controls.maturityDate.value;

        return placement && maturity && maturity <= placement
          ? { server: 'Maturity date must be later than the placement date' }
          : null;
      },
    ]);

    group.controls.indexCurrencyRate.setValidators([
      Validators.min(0.0001),
      () => group.controls.indexCurrencyId.value !== null && group.controls.indexCurrencyRate.value === null
        ? { server: 'Index currency rate is required when index currency is selected' }
        : null,
    ]);

    group.controls.indexCurrencyId.valueChanges
      .subscribe(() => {
        if (group.controls.indexCurrencyId.value === null) {
          group.controls.indexCurrencyRate.reset(null);
        }
      });

    return group;
  }
}
