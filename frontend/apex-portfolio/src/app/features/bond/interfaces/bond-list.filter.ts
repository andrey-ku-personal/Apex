import { PaginationFilter } from '../../../shared/components/filter/models/pagination-filter.model';

export interface BondListFilter extends PaginationFilter {
  issuerId?: number | null;
  indexCurrencyId?: number | null;
  isRefinancingLinked?: boolean | null;
}
