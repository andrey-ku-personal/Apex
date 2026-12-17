import { ChangeDetectionStrategy, Component, DestroyRef, effect, inject, OnInit, signal } from '@angular/core';
import { takeUntilDestroyed, toSignal } from '@angular/core/rxjs-interop';
import { ReactiveFormsModule } from '@angular/forms';
import { TuiButton, TuiLoader } from '@taiga-ui/core';
import type { TuiDialogContext } from '@taiga-ui/core';
import { TuiButtonLoading } from '@taiga-ui/kit';
import { injectContext } from '@taiga-ui/polymorpheus';
import { FormSelect } from '../../../../../shared/components/form/form-select/form-select';
import { FormText } from '../../../../../shared/components/form/form-text/form-text';
import { EDIT_ID } from '../../../../../shared/components/form/edit-id';
import { MetadataModel } from '../../../../../shared/models/metadata.model';
import { METADATA_DATA_SECTION_TYPES, METADATA_TYPE_OPTIONS, MetadataType } from '../../../../../shared/enums/metadata-type';
import { MetadataApiService } from '../../services/metadata-api.service';
import { MetadataFormFactory } from './factories/metadata-form.factory';
import { MetadataBrokerSchedule } from './forms/metadata-broker-schedule/metadata-broker-schedule';
import { parseBrokerSchedule } from './forms/metadata-broker-schedule/helpers/broker-schedule.helper';
import { BrokerScheduleModel } from './models/broker-schedule.model';

@Component({
  selector: 'app-metadata-form',
  imports: [ReactiveFormsModule, TuiButton, TuiButtonLoading, TuiLoader, FormSelect, FormText, MetadataBrokerSchedule],
  templateUrl: './metadata-form.html',
  styleUrl: './metadata-form.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class MetadataForm implements OnInit {
  private readonly apiService = inject(MetadataApiService);
  private readonly factory = inject(MetadataFormFactory);
  private readonly context = injectContext<TuiDialogContext<MetadataModel>>();
  private readonly destroyRef = inject(DestroyRef);

  protected readonly typeOptions = METADATA_TYPE_OPTIONS;
  protected readonly metadataType = MetadataType;
  protected readonly editId = inject(EDIT_ID, { optional: true });
  protected readonly loading = signal(this.editId !== null);
  protected readonly form = this.factory.createForm();
  protected readonly submitting = signal(false);

  protected readonly typeValue = toSignal(this.form.controls.type.valueChanges, {
    initialValue: this.form.controls.type.value,
  });

  constructor() {
    effect(() => {
      if (!METADATA_DATA_SECTION_TYPES.has(this.typeValue())) {
        this.form.controls.data.reset(null);
      }
    });
  }

  ngOnInit(): void {
    if (this.editId !== null) {
      this.getMetadata(this.editId);
    }
  }

  private getMetadata(id: number): void {
    this.apiService.get(id)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (metadata) => {
          this.form.patchValue({ ...metadata, data: this.parseData(metadata.type, metadata.data ?? null) });
          this.form.controls.type.disable();
          this.loading.set(false);
        },
        error: () => this.context.$implicit.complete(),
      });
  }

  private parseData(type: MetadataType, data: string | null): BrokerScheduleModel | null {
    switch (type) {
      case MetadataType.Broker:
        return parseBrokerSchedule(data);
      default:
        return null;
    }
  }

  protected cancel(): void {
    this.context.$implicit.complete();
  }

  protected submit(): void {
    if (this.form.invalid || this.submitting()) {
      this.form.markAllAsTouched();
      return;
    }

    const { id, type, name, data } = this.form.getRawValue();

    this.submitting.set(true);
    this.form.disable();

    const payload = {
      type,
      name: name.trim(),
      data: data === null ? null : JSON.stringify(data),
    };

    const request$ = id
      ? this.apiService.update(id, { id, ...payload })
      : this.apiService.create(payload);

    request$.subscribe({
      next: (saved) => this.context.completeWith(saved),
      error: () => {
        this.submitting.set(false);
        this.form.enable();
        if (this.editId !== null) {
          this.form.controls.type.disable();
        }
        this.form.controls.name.setErrors({ server: 'Failed to save the record. This name may already exist within the type.' });
        this.form.controls.name.markAsTouched();
      },
    });
  }
}
