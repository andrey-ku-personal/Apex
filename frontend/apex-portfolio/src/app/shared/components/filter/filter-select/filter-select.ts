import { ChangeDetectionStrategy, Component, computed, input, output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { TuiDataList, TuiIcon, TuiInput } from '@taiga-ui/core';
import { TuiSelect } from '@taiga-ui/kit';
import { OptionModel } from '../../../models/option.model';

@Component({
  selector: 'app-filter-select',
  imports: [FormsModule, TuiDataList, TuiIcon, TuiInput, TuiSelect],
  templateUrl: './filter-select.html',
  styleUrl: './filter-select.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class FilterSelect {
  public readonly placeholder = input('');
  public readonly size = input<'s' | 'm' | 'l'>('m');
  public readonly options = input<OptionModel[]>([]);
  public readonly value = input<string | number | null>(null);
  public readonly valueChange = output<string | number | null>();

  private readonly labels = computed(() =>
    new Map(this.options().map((option) => [option.value, option.label])));

  protected readonly stringify = computed(() => {
    const labels = this.labels();

    return (value: string | number) => labels.get(value) ?? String(value);
  });

  protected onValueChange(value: string | number | null): void {
    this.valueChange.emit(value);
  }
}
