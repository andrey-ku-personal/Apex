import { PaginationFilter } from '../../../shared/components/filter/models/pagination-filter.model';

export interface CouponListFilter extends PaginationFilter {
  bondTicker: string;
}
