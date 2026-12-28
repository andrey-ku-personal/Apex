import { PaginationFilter } from '../../../shared/components/filter/models/pagination-filter.model';
import { OperationType } from '../../../shared/enums/operation-type';

export interface OperationListFilter extends PaginationFilter {
  bondTicker?: string | null;
  type?: OperationType | null;
  dateFrom?: string | null;
  dateTo?: string | null;
}
