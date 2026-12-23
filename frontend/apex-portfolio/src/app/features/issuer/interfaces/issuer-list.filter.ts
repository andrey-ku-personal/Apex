import { PaginationFilter } from '../../../shared/components/filter/models/pagination-filter.model';

export interface IssuerListFilter extends PaginationFilter {
  sectorId?: number | null;
  riskRatingId?: number | null;
}
