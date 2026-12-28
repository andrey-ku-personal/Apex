import { DecimalPipe } from '@angular/common';
import { ChangeDetectionStrategy, Component, computed, DestroyRef, inject, signal } from '@angular/core';
import { takeUntilDestroyed, toSignal } from '@angular/core/rxjs-interop';
import { ReactiveFormsModule } from '@angular/forms';
import { TuiButton } from '@taiga-ui/core';
import type { TuiDialogContext } from '@taiga-ui/core';
import { TuiButtonLoading } from '@taiga-ui/kit';
import { injectContext } from '@taiga-ui/polymorpheus';
import { OperationFormFactory } from '../../factories/bond-operation-form.factory';
import { FormNumber } from '../../../../shared/components/form/form-number/form-number';
import { FormDate } from '../../../../shared/components/form/form-date/form-date';
import { OperationApiService } from '../../services/operation-api.service';
import { ToastService } from '../../../../core/toast.service';
import { OperationModel } from '../../models/bond-operation.model';
import { OPERATION_BOND } from '../../injectors/bond-operation.injector';
import { OperationType } from '../../../../shared/enums/operation-type';

@Component({
  selector: 'app-operation-dialog',
  imports: [ReactiveFormsModule, TuiButton, TuiButtonLoading, DecimalPipe, FormDate, FormNumber],
  providers: [OperationApiService],
  templateUrl: './bond-operation-dialog.html',
  styleUrl: './bond-operation-dialog.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class BondOperationDialog {
  private readonly api = inject(OperationApiService);
  private readonly factory = inject(OperationFormFactory);
  private readonly context = injectContext<TuiDialogContext<OperationModel>>();
  private readonly destroyRef = inject(DestroyRef);
  private readonly toast = inject(ToastService);

  protected readonly operationType = OperationType;
  protected readonly bond = inject(OPERATION_BOND);

  protected readonly form = this.factory.createForm();
  protected readonly submitting = signal(false);

  private readonly formValue = toSignal(this.form.valueChanges, {
    initialValue: this.form.getRawValue(),
  });

  constructor() {

    if (this.bond.operation) {
      this.form.patchValue({
        type: this.bond.operation.type,
        date: this.bond.operation.date,
        price: this.bond.operation.price,
        count: this.bond.operation.count,
        commission: this.bond.operation.commission,
      });
    }
  }

  protected readonly isBuy = computed(() => this.formValue().type === OperationType.Buy);

  protected readonly total = computed(() => {
    const { price, count, commission } = this.formValue();

    const principal = (price ?? 0) * (count ?? 0);

    return this.isBuy() ? principal + (commission ?? 0) : principal - (commission ?? 0);
  });

  protected selectType(type: OperationType): void {
    this.form.controls.type.setValue(type);
    this.form.controls.type.markAsTouched();
  }

  protected cancel(): void {
    this.context.$implicit.complete();
  }

  protected submit(): void {
    if (this.form.invalid || this.submitting()) {
      this.form.markAllAsTouched();
      return;
    }

    const data = this.form.getRawValue();

    const request: OperationModel = {
      bondTicker: this.bond.ticker,
      type: data.type,
      date: data.date!,
      count: data.count!,
      price: data.price!,
      commission: data.commission ?? 0,
    };

    this.submitting.set(true);
    this.form.disable();

    const request$ = this.bond.operation
      ? this.api.update(this.bond.operation.id, request)
      : this.api.create(request);

    request$
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (operation) => this.context.completeWith(operation),
        error: () => {
          this.submitting.set(false);
          this.form.enable();
          this.toast.showError('Operations', 'Failed to save the operation');
        },
      });
  }
}
