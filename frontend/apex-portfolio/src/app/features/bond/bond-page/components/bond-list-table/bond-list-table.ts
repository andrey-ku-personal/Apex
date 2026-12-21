import { Component, input, output } from '@angular/core';
import { DatePipe } from '@angular/common';
import { TuiLoader } from '@taiga-ui/core';
import { BondListViewModel } from '../../../models/bond-list-view.model';
@Component({
  imports: [DatePipe, TuiLoader],
  selector: 'app-bond-list-table',
  styleUrl: './bond-list-table.scss',
  templateUrl: './bond-list-table.html',
})
export class BondListTable {
  public readonly rows = input.required<BondListViewModel[]>();
  public readonly loading = input(false);

  public readonly editRow = output<BondListViewModel>();

  protected onRowClick(row: BondListViewModel): void {
    this.editRow.emit(row);
  }
}
