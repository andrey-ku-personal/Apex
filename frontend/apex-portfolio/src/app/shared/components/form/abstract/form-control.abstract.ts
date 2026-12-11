import { Directive, Injector, inject } from '@angular/core';
import { ControlValueAccessor, FormControl, NgControl } from '@angular/forms';

@Directive()
export abstract class FormControlAbstract<V> implements ControlValueAccessor {
  protected readonly injector = inject(Injector);

  protected value: V = null!;
  protected disabled = false;

  protected ngControl: NgControl = null!;

  get control(): FormControl {
    return this.ngControl?.control as FormControl;
  }

  get invalid(): boolean {
    return !!this.control?.invalid && !!this.control?.touched;
  }

  ngOnInit(): void {
    this.ngControl = this.injector.get(NgControl);
  }

  // === ControlValueAccessor ===

  public onChange: (value: V) => void = () => {};
  public onTouch: () => void = () => {};

  writeValue(value: V): void {
    this.value = value;
  }

  registerOnChange(fn: (value: V) => void): void {
    this.onChange = fn;
  }

  registerOnTouched(fn: () => void): void {
    this.onTouch = fn;
  }

  setDisabledState(isDisabled: boolean): void {
    this.disabled = isDisabled;
  }
}
