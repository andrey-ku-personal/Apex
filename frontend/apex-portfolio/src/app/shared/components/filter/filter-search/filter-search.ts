import { ChangeDetectionStrategy, Component, input, output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { Subject, debounceTime, distinctUntilChanged, map } from 'rxjs';
import { TuiInput } from '@taiga-ui/core';

@Component({
  selector: 'app-filter-search',
  imports: [FormsModule, TuiInput],
  templateUrl: './filter-search.html',
  styleUrl: './filter-search.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class FilterSearch {
  public readonly placeholder = input('');
  public readonly maxlength = input<number | null>(null);
  public readonly value = input('');
  public readonly valueChange = output<string>();

  private readonly search$ = new Subject<string>();

  constructor() {
    this.search$
      .pipe(
        map((value) => value.trim()),
        debounceTime(300),
        distinctUntilChanged(),
        takeUntilDestroyed()
      )
      .subscribe((value) => this.valueChange.emit(value));
  }

  protected onInput(value: string): void {
    this.search$.next(value);
  }
}
