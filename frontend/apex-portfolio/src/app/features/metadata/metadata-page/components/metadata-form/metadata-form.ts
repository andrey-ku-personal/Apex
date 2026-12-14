import { ChangeDetectionStrategy, Component, inject, signal } from '@angular/core';
import { ReactiveFormsModule } from '@angular/forms';
import { TuiButton } from '@taiga-ui/core';
import type { TuiDialogContext } from '@taiga-ui/core';
import { TuiButtonLoading } from '@taiga-ui/kit';
import { injectContext } from '@taiga-ui/polymorpheus';
import { FormSelect } from '../../../../../shared/components/form/form-select/form-select';
import { FormText } from '../../../../../shared/components/form/form-text/form-text';
import { MetadataFormFactory } from './forms/metadata-form.factory';
import { MetadataModel } from './models/metadata.model';
import { METADATA_TYPE_OPTIONS } from '../../../../../shared/enums/metadata-type';
import { MetadataApiService } from '../../services/metadata-api.service';

@Component({
  selector: 'app-metadata-form',
  imports: [ReactiveFormsModule, TuiButton, TuiButtonLoading, FormSelect, FormText],
  templateUrl: './metadata-form.html',
  styleUrl: './metadata-form.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class MetadataForm {
  private readonly apiService = inject(MetadataApiService);
  private readonly factory = inject(MetadataFormFactory);
  private readonly context = injectContext<TuiDialogContext<MetadataModel>>();

  protected readonly typeOptions = METADATA_TYPE_OPTIONS;
  protected readonly form = this.factory.createForm();
  protected readonly submitting = signal(false);

  protected cancel(): void {
    this.context.$implicit.complete();
  }

  protected submit(): void {
    if (this.form.invalid || this.submitting()) {
      this.form.markAllAsTouched();
      return;
    }

    const { type, name } = this.form.getRawValue();

    this.submitting.set(true);
    this.form.disable();

    this.apiService.create({ type, name: name.trim() }).subscribe({
      next: (created) => this.context.completeWith(created),
      error: () => {
        this.submitting.set(false);
        this.form.enable();
        this.form.controls.name.setErrors({ server: 'Не удалось создать запись. Возможно, такое название уже есть в этом типе.' });
        this.form.controls.name.markAsTouched();
      },
    });
  }
}
