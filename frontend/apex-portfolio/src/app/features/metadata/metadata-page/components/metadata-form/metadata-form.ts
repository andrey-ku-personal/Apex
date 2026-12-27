import { ChangeDetectionStrategy, Component, DestroyRef, inject, InjectionToken, OnInit, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { ReactiveFormsModule } from '@angular/forms';
import { TuiButton, TuiLoader } from '@taiga-ui/core';
import type { TuiDialogContext } from '@taiga-ui/core';
import { TuiButtonLoading } from '@taiga-ui/kit';
import { injectContext } from '@taiga-ui/polymorpheus';
import { FormSelect } from '../../../../../shared/components/form/form-select/form-select';
import { FormText } from '../../../../../shared/components/form/form-text/form-text';
import { EDIT_ID } from '../../../../../shared/components/form/edit-id';
import { METADATA_TYPE_OPTIONS, MetadataType } from '../../../../../shared/enums/metadata-type';
import { MetadataModel } from '../../../../../shared/models/metadata.model';
import { MetadataApiService } from '../../services/metadata-api.service';
import { MetadataFormFactory } from './factories/metadata-form.factory';

export const METADATA_TYPE = new InjectionToken<MetadataType>('METADATA_TYPE');

@Component({
  selector: 'app-metadata-form',
  imports: [ReactiveFormsModule, TuiButton, TuiButtonLoading, TuiLoader, FormSelect, FormText],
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
  protected readonly editId = inject(EDIT_ID, { optional: true });
  protected readonly createType = inject(METADATA_TYPE, { optional: true });
  protected readonly loading = signal(this.editId !== null);
  protected readonly form = this.factory.createForm();
  protected readonly submitting = signal(false);

  ngOnInit(): void {
    if (this.editId !== null) {
      this.getMetadata(this.editId);
    } else if (this.createType !== null) {
      this.form.controls.type.setValue(this.createType);
      this.form.controls.type.disable();
    }
  }

  private getMetadata(id: number): void {
    this.apiService.get(id)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (metadata) => {
          this.form.patchValue(metadata);
          this.form.controls.type.disable();
          this.loading.set(false);
        },
        error: () => this.context.$implicit.complete(),
      });
  }

  protected cancel(): void {
    this.context.$implicit.complete();
  }

  protected submit(): void {
    if (this.form.invalid || this.submitting()) {
      this.form.markAllAsTouched();
      return;
    }

    const { id, type, name } = this.form.getRawValue();

    this.submitting.set(true);
    this.form.disable();

    const payload = {
      type,
      name: name.trim(),
    };

    const request$ = id
      ? this.apiService.update(id, { id, ...payload })
      : this.apiService.create(payload);

    request$.subscribe({
      next: (saved) => this.context.completeWith(saved),
      error: () => {
        this.submitting.set(false);
        this.form.enable();
        this.form.controls.type.disable();
        this.form.controls.name.setErrors({ server: 'Failed to save the record. This name may already exist within the type.' });
        this.form.controls.name.markAsTouched();
      },
    });
  }
}
