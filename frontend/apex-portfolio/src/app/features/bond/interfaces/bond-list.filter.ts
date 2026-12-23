import { PaginationFilter } from '../../../shared/components/filter/models/pagination-filter.model';

export interface BondListFilter extends PaginationFilter {
  currencyId?: number | null;
  paymentFrequencyId?: number | null;
  sectorId?: number | null;
  creditRatingId?: number | null;
}
