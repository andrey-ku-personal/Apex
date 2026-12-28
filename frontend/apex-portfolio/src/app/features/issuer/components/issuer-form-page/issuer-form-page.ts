import { ChangeDetectionStrategy, Component, DestroyRef, inject, input, OnInit, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { ReactiveFormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { TuiButton, TuiLoader } from '@taiga-ui/core';
import { TuiButtonLoading } from '@taiga-ui/kit';
import { FormText } from '../../../../shared/components/form/form-text/form-text';
import { MetadataSelect } from '../../../../shared/components/form/metadata-select/metadata-select';
import { Divider } from '../../../../shared/components/divider/divider/divider';
import { MetadataType } from '../../../../shared/enums/metadata-type';
import { MetadataModel } from '../../../../shared/models/metadata.model';
import { ToastService } from '../../../../core/toast.service';
import { IssuerModel } from '../../models/issuer.model';
import { IssuerApiService } from '../../services/issuer-api.service';
import { IssuerFormFactory } from '../../factories/issuer-form.factory';

@Component({
  selector: 'app-issuer-form-page',
  imports: [ReactiveFormsModule, TuiButton, TuiButtonLoading, TuiLoader, FormText, MetadataSelect, Divider],
  providers: [IssuerApiService],
  templateUrl: './issuer-form-page.html',
  styleUrl: './issuer-form-page.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class IssuerFormPage implements OnInit {
  private readonly issuerApi = inject(IssuerApiService);
  private readonly factory = inject(IssuerFormFactory);
  private readonly router = inject(Router);
  private readonly destroyRef = inject(DestroyRef);
  private readonly toast = inject(ToastService);

  public readonly id = input<string | null>(null);

  protected readonly metadataType = MetadataType;
  protected readonly form = this.factory.createForm();
  protected readonly loading = signal(false);
  protected readonly submitting = signal(false);

  ngOnInit(): void {
    const id = Number(this.id());

    if (!Number.isNaN(id)) {
      this.loading.set(true);
      this.getIssuer(id);
    }
  }

  private getIssuer(id: number): void {
    this.issuerApi.get(id)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (issuer) => {
          this.form.patchValue({
            id: issuer.id,
            name: issuer.name,
            sectorId: issuer.sector?.id ?? null,
            subSectorId: issuer.subSector?.id ?? null,
            riskRatingId: issuer.riskRating?.id ?? null,
            trustLevelId: issuer.trustLevel?.id ?? null,
            legalFormId: issuer.legalForm?.id ?? null,
          });
          this.loading.set(false);
        },
        error: () => {
          this.toast.showError('Issuers', 'Failed to load the issuer');
          void this.router.navigate(['/issuer']);
        },
      });
  }

  protected cancel(): void {
    void this.router.navigate(['/issuer']);
  }

  protected submit(): void {
    if (this.form.invalid || this.submitting()) {
      this.form.markAllAsTouched();
      return;
    }

    const { id, name, sectorId, subSectorId, riskRatingId, trustLevelId, legalFormId } = this.form.getRawValue();

    this.submitting.set(true);
    this.form.disable();

    const request: IssuerModel = {
      id,
      name: name.trim(),
      sector: sectorId === null ? null : { id: sectorId } as MetadataModel,
      subSector: subSectorId === null ? null : { id: subSectorId } as MetadataModel,
      riskRating: riskRatingId === null ? null : { id: riskRatingId } as MetadataModel,
      trustLevel: trustLevelId === null ? null : { id: trustLevelId } as MetadataModel,
      legalForm: legalFormId === null ? null : { id: legalFormId } as MetadataModel,
    };

    const request$ = id
      ? this.issuerApi.update(id, request)
      : this.issuerApi.create(request);

    request$.subscribe({
      next: () => {
        this.toast.showSuccess('Issuers', 'Record saved');
        void this.router.navigate(['/issuer']);
      },
      error: () => {
        this.submitting.set(false);
        this.form.enable();
        this.form.controls.name.setErrors({ server: 'Failed to save the record. This name may already exist.' });
        this.form.controls.name.markAsTouched();
      },
    });
  }
}
