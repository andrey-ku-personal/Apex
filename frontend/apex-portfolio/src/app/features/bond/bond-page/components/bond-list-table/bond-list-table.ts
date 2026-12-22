import { Component, input, output } from '@angular/core';
import { DatePipe } from '@angular/common';
import { TuiButton, TuiLoader } from '@taiga-ui/core';
import { BondListViewModel } from '../../../models/bond-list-view.model';
@Component({
  imports: [DatePipe, TuiButton, TuiLoader],
  selector: 'app-bond-list-table',
  styleUrl: './bond-list-table.scss',
  templateUrl: './bond-list-table.html',
})
export class BondListTable {
  public readonly rows = input.required<BondListViewModel[]>();
  public readonly loading = input(false);

  public readonly editRow = output<BondListViewModel>();
  public readonly operationRow = output<BondListViewModel>();
  public readonly deleteRow = output<BondListViewModel>();

  protected onRowClick(row: BondListViewModel): void {
    this.editRow.emit(row);
  }

  protected onOperationClick(row: BondListViewModel): void {
    this.operationRow.emit(row);
  }

  protected onDeleteClick(row: BondListViewModel): void {
    this.deleteRow.emit(row);
  }
}
