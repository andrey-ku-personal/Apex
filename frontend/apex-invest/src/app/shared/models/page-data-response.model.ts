export interface PaginatedResult<T> {
  totalCount: number;
  data: T[];
}