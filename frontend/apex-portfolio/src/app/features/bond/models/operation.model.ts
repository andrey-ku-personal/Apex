import { OperationType } from '../enums/operation-type';

export interface OperationModel {
  bondTicker: string;
  type: OperationType;
  date: string;
  count: number;
  price: number;
  commission: number;
}

export interface OperationListModel {
  id: number;
  bondTicker: string;
  type: OperationType;
  date: string;
  count: number;
  price: number;
  commission: number;
}

export interface OperationListViewModel extends OperationListModel {
  amount: number;
}

export interface OperationBondModel {
  ticker: string;
  currency: string;
  operation?: OperationListModel;
}
