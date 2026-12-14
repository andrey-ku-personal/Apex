import { MetadataType } from "../../../../shared/enums/metadata-type";
import { PaginationFilter } from "../../../../shared/components/filter/models/pagination-filter.model";

export interface MetadataListFilter extends PaginationFilter {
  type?: MetadataType | null;
}
