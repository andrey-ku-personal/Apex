import { Injectable } from '@angular/core';
import { FormArray, FormControl, FormGroup, Validators } from '@angular/forms';
import { TuiTime } from '@taiga-ui/cdk';
import { WEEK_DAYS } from '../models/broker-schedule.model';

export type SlotGroup = FormGroup<{
  from: FormControl<TuiTime | null>;
  to: FormControl<TuiTime | null>;
}>;

export type BrokerScheduleFormGroup = FormGroup<{
  days: FormArray<FormControl<boolean | null>>;
  slots: FormArray<SlotGroup>;
}>;

@Injectable({ providedIn: 'root' })
export class BrokerScheduleFormFactory {
  public createForm(): BrokerScheduleFormGroup {
    return new FormGroup({
      days: new FormArray(WEEK_DAYS.map(() => new FormControl<boolean | null>(false))),
      slots: new FormArray<SlotGroup>([this.createSlot()]),
    });
  }

  public createSlot(from: TuiTime | null = null, to: TuiTime | null = null): SlotGroup {
    return new FormGroup({
      from: new FormControl<TuiTime | null>(from, Validators.required),
      to: new FormControl<TuiTime | null>(to, Validators.required),
    });
  }
}
