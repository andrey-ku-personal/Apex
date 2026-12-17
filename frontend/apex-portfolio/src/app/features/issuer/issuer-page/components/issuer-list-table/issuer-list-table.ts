import { Component, input, output } from '@angular/core';
import { TuiIcon, TuiLoader } from '@taiga-ui/core';
import { IssuerModel } from '../../../models/issuer.model';

@Component({
  imports: [TuiIcon, TuiLoader],
  selector: 'app-issuer-list-table',
  styleUrl: './issuer-list-table.scss',
  templateUrl: './issuer-list-table.html',
})
export class IssuerListTable {
  public readonly rows = input.required<IssuerModel[]>();
  public readonly loading = input(false);

  public readonly editRow = output<IssuerModel>();
  public readonly deleteRow = output<IssuerModel>();

  protected onRowClick(row: IssuerModel): void {
    this.editRow.emit(row);
  }

  protected onDeleteClick(event: Event, row: IssuerModel): void {
    event.stopPropagation();
    this.deleteRow.emit(row);
  }
}
