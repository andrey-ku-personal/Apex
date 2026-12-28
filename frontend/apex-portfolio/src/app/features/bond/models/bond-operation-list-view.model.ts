import { OperationType } from "../../../shared/enums/operation-type";

export interface BondOperationListModel {
  id: number;
  bondTicker: string;
  type: OperationType;
  date: string;
  count: number;
  price: number;
  commission: number;
}

export interface BondOperationListViewModel extends BondOperationListModel {
  amount: number;
}