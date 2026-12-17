import { MetadataType } from '../enums/metadata-type';
import { PaginationFilter } from '../components/filter/models/pagination-filter.model';

export interface MetadataListFilter extends PaginationFilter {
  type?: MetadataType | null;
}
