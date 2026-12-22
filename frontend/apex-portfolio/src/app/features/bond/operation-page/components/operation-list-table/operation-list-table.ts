import { DatePipe, DecimalPipe } from '@angular/common';
import { Component, input } from '@angular/core';
import { TuiLoader } from '@taiga-ui/core';
import { OperationType } from '../../../enums/operation-type';
import { OperationListViewModel } from '../../../models/operation.model';

@Component({
  imports: [DatePipe, DecimalPipe, TuiLoader],
  selector: 'app-operation-list-table',
  styleUrl: './operation-list-table.scss',
  templateUrl: './operation-list-table.html',
})
export class OperationListTable {
  public readonly rows = input.required<OperationListViewModel[]>();
  public readonly loading = input(false);

  protected readonly operationType = OperationType;
}
