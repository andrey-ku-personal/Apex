import { inject, Injectable } from "@angular/core";
import { FormControl, FormGroup, NonNullableFormBuilder, Validators } from "@angular/forms";
import { MetadataType } from "../../../../../../shared/enums/metadata-type";
import { MetadataModel } from "../../../../../../shared/models/metadata.model";
import { BrokerScheduleModel } from "../models/broker-schedule.model";

export type MetadataFormGroup = FormGroup<{
  id: FormControl<number>;
  name: FormControl<string>;
  type: FormControl<MetadataType>;
  data: FormControl<BrokerScheduleModel | null>;
}>;

@Injectable({ providedIn: 'root' })
export class MetadataFormFactory {
  private readonly fb = inject(NonNullableFormBuilder);

  public createForm(metadata?: Partial<MetadataModel>): MetadataFormGroup {
    return this.fb.group({
      id: [metadata?.id ?? 0],
      name: [metadata?.name ?? '', [Validators.required, Validators.maxLength(128)]],
      type: [metadata?.type ?? MetadataType.Currency, [Validators.required]],
      data: this.fb.control<BrokerScheduleModel | null>(null),
    });
  }
}
