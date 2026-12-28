import { OperationType } from "../../../shared/enums/operation-type";
import { BondOperationListModel } from "./bond-operation-list-view.model";

export interface OperationModel {
  bondTicker: string;
  type: OperationType;
  date: string;
  count: number;
  price: number;
  commission: number;
}

export interface BondOperationModel {
  ticker: string;
  currency: string;
  operation?: BondOperationListModel;
}
