import { ChangeDetectionStrategy, Component, DestroyRef, forwardRef, inject } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import {
  AbstractControl,
  ControlValueAccessor,
  FormArray,
  NG_VALIDATORS,
  NG_VALUE_ACCESSOR,
  ReactiveFormsModule,
  TouchedChangeEvent,
  ValidationErrors,
  Validator,
} from '@angular/forms';
import { TuiButton } from '@taiga-ui/core';
import { filter } from 'rxjs';
import { FormCheckbox } from '../../../../../../../shared/components/form/form-checkbox/form-checkbox';
import { FormTime } from '../../../../../../../shared/components/form/form-time/form-time';
import { BrokerScheduleFormFactory, SlotGroup } from '../../factories/broker-schedule-form.factory';
import { BrokerScheduleModel, WEEK_DAYS } from '../../models/broker-schedule.model';
import { timeFromString } from './helpers/broker-schedule.helper';

@Component({
  selector: 'app-metadata-broker-schedule',
  imports: [ReactiveFormsModule, TuiButton, FormCheckbox, FormTime],
  providers: [
    {
      provide: NG_VALUE_ACCESSOR,
      useExisting: forwardRef(() => MetadataBrokerSchedule),
      multi: true,
    },
    {
      provide: NG_VALIDATORS,
      useExisting: forwardRef(() => MetadataBrokerSchedule),
      multi: true,
    },
  ],
  templateUrl: './metadata-broker-schedule.html',
  styleUrl: './metadata-broker-schedule.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class MetadataBrokerSchedule implements ControlValueAccessor, Validator {
  protected readonly weekDays = WEEK_DAYS;

  private readonly factory = inject(BrokerScheduleFormFactory);
  private readonly destroyRef = inject(DestroyRef);

  protected readonly form = this.factory.createForm();

  private onChange: (value: BrokerScheduleModel | null) => void = () => {};
  private onTouch: () => void = () => {};
  private hostControl: AbstractControl | null = null;
  private patching = false;

  constructor() {
    this.form.valueChanges
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe(() => {
        if (this.patching) {
          return;
        }
        this.onTouch();
        this.onChange(this.value);
      });
  }

  validate(control: AbstractControl): ValidationErrors | null {
    if (this.hostControl === null) {
      this.hostControl = control;
      control.events
        .pipe(
          filter((event) => event instanceof TouchedChangeEvent),
          takeUntilDestroyed(this.destroyRef),
        )
        .subscribe(() => this.form.markAllAsTouched());
    }

    return this.valid ? null : { schedule: true };
  }

  writeValue(value: BrokerScheduleModel | null): void {
    this.patching = true;
    this.patch(value);
    this.patching = false;
  }

  registerOnChange(fn: (value: BrokerScheduleModel | null) => void): void {
    this.onChange = fn;
  }

  registerOnTouched(fn: () => void): void {
    this.onTouch = fn;
  }

  setDisabledState(isDisabled: boolean): void {
    if (isDisabled) {
      this.form.disable();
    } else {
      this.form.enable();
    }
  }

  protected get slots(): FormArray<SlotGroup> {
    return this.form.controls.slots;
  }

  private get valid(): boolean {
    const hasDays = this.form.controls.days.controls.some((day) => day.value);
    const slotsValid = this.slots.length > 0 && this.slots.valid && this.slots.controls.every((slot) => {
      const from = slot.controls.from.value?.toString();
      const to = slot.controls.to.value?.toString();
      return !!from && !!to && from < to;
    });

    return hasDays && slotsValid;
  }

  private get value(): BrokerScheduleModel {
    return {
      days: this.form.controls.days.controls
        .map((day, index) => (day.value ? index + 1 : null))
        .filter((day): day is number => day !== null),
      slots: this.slots.controls.map((slot) => ({
        from: slot.controls.from.value?.toString() ?? '',
        to: slot.controls.to.value?.toString() ?? '',
      })),
    };
  }

  private patch(value: BrokerScheduleModel | null): void {
    const days = value?.days ?? [];
    const slots = value?.slots ?? [];

    this.form.controls.days.controls.forEach((day, index) =>
      day.setValue(days.includes(index + 1)));

    this.slots.clear();

    if (slots.length) {
      for (const slot of slots) {
        this.slots.push(this.factory.createSlot(timeFromString(slot?.from), timeFromString(slot?.to)));
      }
    } else {
      this.addSlot();
    }
  }

  protected addSlot(): void {
    this.slots.push(this.factory.createSlot());
  }

  protected removeSlot(index: number): void {
    this.slots.removeAt(index);
  }
}
