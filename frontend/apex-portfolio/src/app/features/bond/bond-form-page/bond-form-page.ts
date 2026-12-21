import { ChangeDetectionStrategy, Component, computed, DestroyRef, inject, input, OnInit, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { ReactiveFormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { TuiButton, TuiLoader } from '@taiga-ui/core';
import { TuiButtonLoading } from '@taiga-ui/kit';
import { FormText } from '../../../shared/components/form/form-text/form-text';
import { FormDate } from '../../../shared/components/form/form-date/form-date';
import { FormNumber } from '../../../shared/components/form/form-number/form-number';
import { FormCheckbox } from '../../../shared/components/form/form-checkbox/form-checkbox';
import { MetadataSelect } from '../../../shared/components/form/metadata-select/metadata-select';
import { IssuerSelect } from '../../../shared/components/form/issuer-select/issuer-select';
import { MetadataType } from '../../../shared/enums/metadata-type';
import { MetadataListModel } from '../../../shared/models/metadata-list.models';
import { MetadataListApiService } from '../../../shared/services/metadata-list-api.service';
import { IssuerRefModel } from '../../../shared/models/issuer-ref.model';
import { ToastService } from '../../../core/toast.service';
import { BondModel } from '../models/bond.model';
import { BondApiService } from '../services/bond-api.service';
import { BondFormFactory } from './factories/bond-form.factory';

@Component({
  selector: 'app-bond-form-page',
  imports: [ReactiveFormsModule, TuiButton, TuiButtonLoading, TuiLoader, FormText, FormDate, FormNumber, FormCheckbox, MetadataSelect, IssuerSelect],
  providers: [BondApiService],
  templateUrl: './bond-form-page.html',
  styleUrl: './bond-form-page.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class BondFormPage implements OnInit {
  private readonly bondApi = inject(BondApiService);
  private readonly metadataApi = inject(MetadataListApiService);
  private readonly factory = inject(BondFormFactory);
  private readonly router = inject(Router);
  private readonly destroyRef = inject(DestroyRef);
  private readonly toast = inject(ToastService);

  public readonly ticker = input<string | null>(null);

  protected readonly metadataType = MetadataType;
  protected readonly form = this.factory.createForm();
  protected readonly loading = signal(false);
  protected readonly submitting = signal(false);
  protected readonly isEdit = signal(false);
  protected readonly currencies = signal<MetadataListModel[]>([]);

  protected readonly title = computed(() => this.isEdit() ? 'Edit bond' : 'New bond');

  ngOnInit(): void {
    this.loadCurrencies();

    const ticker = this.ticker();

    if (!ticker) {
      return;
    }

    this.isEdit.set(true);
    this.form.controls.ticker.disable();
    this.loading.set(true);
    this.getBond(ticker);
  }

  protected selectCurrency(id: number): void {
    this.form.controls.currencyId.setValue(id);
    this.form.controls.currencyId.markAsTouched();
  }

  private loadCurrencies(): void {
    this.metadataApi.getList({ pageNumber: 0, pageSize: 0, isAscending: true, type: MetadataType.Currency })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe((result) => this.currencies.set(result.data));
  }

  private getBond(ticker: string): void {
    this.bondApi.get(ticker)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (bond) => {
          this.form.patchValue({
            ticker: bond.ticker,
            issuerId: bond.issuer?.id ?? null,
            currencyId: bond.currencyId,
            paymentFrequencyId: bond.paymentFrequencyId,
            placementDate: bond.placementDate,
            maturityDate: bond.maturityDate,
            paymentDay: bond.paymentDay,
            parPrice: bond.parPrice,
            rate: bond.rate,
            isRefinancingLinked: bond.isRefinancingLinked,
          });
          this.loading.set(false);
        },
        error: () => {
          this.toast.showError('Bonds', 'Failed to load the bond');
          void this.router.navigate(['/bond']);
        },
      });
  }

  protected cancel(): void {
    void this.router.navigate(['/bond']);
  }

  protected submit(): void {
    if (this.form.invalid || this.submitting()) {
      this.form.markAllAsTouched();
      return;
    }
    const data = this.form.getRawValue();

    this.submitting.set(true);
    this.form.disable();

    const request: BondModel = {
      ticker: data.ticker,
      issuer: data.issuerId === null ? null : { id: data.issuerId } as IssuerRefModel,
      currencyId: data.currencyId!,
      paymentFrequencyId: data.paymentFrequencyId!,
      placementDate: data.placementDate!,
      maturityDate: data.maturityDate!,
      paymentDay: data.paymentDay!,
      parPrice: data.parPrice!,
      rate: data.rate!,
      isRefinancingLinked: data.isRefinancingLinked,
    };

    const request$ = this.isEdit()
      ? this.bondApi.update(this.ticker() ?? data.ticker, request)
      : this.bondApi.create(request);

    request$.subscribe({
      next: () => {
        this.toast.showSuccess('Bonds', 'Record saved');
        void this.router.navigate(['/bond']);
      },
      error: () => {
        this.submitting.set(false);
        this.form.enable();

        if (this.isEdit()) {
          this.form.controls.ticker.disable();
        }

        this.form.controls.ticker.setErrors({ server: 'Failed to save the record. This ticker may already exist.' });
        this.form.controls.ticker.markAsTouched();
      },
    });
  }
}
