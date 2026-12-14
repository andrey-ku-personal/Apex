export interface PaginationFilter {
  pageNumber: number;
  pageSize: number;
  sortBy?: string | null;
  isAscending: boolean;
  freeText?: string;
}
