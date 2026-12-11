import {
  ChangeDetectionStrategy,
  Component,
  DestroyRef,
  OnInit,
  computed,
  inject,
  signal,
} from '@angular/core';
import { FormControl, NgControl } from '@angular/forms';
import { ERROR_RESOLVERS } from './error-resolvers';

@Component({
  selector: 'app-form-error',
  templateUrl: './form-error.html',
  styleUrl: './form-error.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class FormError implements OnInit {
  private readonly ngControl = inject(NgControl, { optional: true });
  private readonly destroyRef = inject(DestroyRef);

  private control: FormControl | null = null;
  private readonly revision = signal(0);

  protected readonly message = computed<string | null>(() => {
    this.revision();

    const { errors, touched } = this.control ?? {};

    if (!errors || !touched) {
      return null;
    }

    for (const [key, resolve] of ERROR_RESOLVERS) {
      if (errors[key]) {
        return resolve(errors[key]);
      }
    }

    return 'Некорректное значение';
  });

  ngOnInit(): void {
    this.control = (this.ngControl?.control as FormControl) ?? null;

    if (!this.control) {
      return;
    }

    const subscription = this.control.events.subscribe(() =>
      this.revision.update((value) => value + 1),
    );

    this.destroyRef.onDestroy(() => subscription.unsubscribe());
  }
}
