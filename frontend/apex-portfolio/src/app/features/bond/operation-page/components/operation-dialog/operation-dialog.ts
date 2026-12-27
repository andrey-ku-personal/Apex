import { DecimalPipe } from '@angular/common';
import { ChangeDetectionStrategy, Component, computed, DestroyRef, inject, signal } from '@angular/core';
import { takeUntilDestroyed, toSignal } from '@angular/core/rxjs-interop';
import { ReactiveFormsModule } from '@angular/forms';
import { TuiButton } from '@taiga-ui/core';
import type { TuiDialogContext } from '@taiga-ui/core';
import { TuiButtonLoading } from '@taiga-ui/kit';
import { injectContext } from '@taiga-ui/polymorpheus';
import { FormDate } from '../../../../../shared/components/form/form-date/form-date';
import { FormNumber } from '../../../../../shared/components/form/form-number/form-number';
import { ToastService } from '../../../../../core/toast.service';
import { OperationType } from '../../../enums/operation-type';
import { OperationModel } from '../../../models/operation.model';
import { OperationApiService } from '../../../services/operation-api.service';
import { OperationFormFactory } from './factories/operation-form.factory';
import { OPERATION_BOND } from './operation-bond';

@Component({
  selector: 'app-operation-dialog',
  imports: [ReactiveFormsModule, TuiButton, TuiButtonLoading, DecimalPipe, FormDate, FormNumber],
  providers: [OperationApiService],
  templateUrl: './operation-dialog.html',
  styleUrl: './operation-dialog.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class OperationDialog {
  private readonly api = inject(OperationApiService);
  private readonly factory = inject(OperationFormFactory);
  private readonly context = injectContext<TuiDialogContext<OperationModel>>();
  private readonly destroyRef = inject(DestroyRef);
  private readonly toast = inject(ToastService);

  protected readonly operationType = OperationType;
  protected readonly bond = inject(OPERATION_BOND);

  protected readonly form = this.factory.createForm();
  protected readonly submitting = signal(false);
  protected readonly operation = this.bond.operation;

  private readonly formValue = toSignal(this.form.valueChanges, {
    initialValue: this.form.getRawValue(),
  });

  constructor() {
    const operation = this.bond.operation;

    if (operation) {
      this.form.patchValue({
        type: operation.type,
        date: operation.date,
        price: operation.price,
        count: operation.count,
        commission: operation.commission,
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

    const { type, date, price, count, commission } = this.form.getRawValue();

    const request: OperationModel = {
      bondTicker: this.bond.ticker,
      type,
      date: date!,
      count: count!,
      price: price!,
      commission: commission ?? 0,
    };

    this.submitting.set(true);
    this.form.disable();

    const request$ = this.operation
      ? this.api.update(this.operation.id, request)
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
