import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { CouponListFilter } from '../interfaces/coupon-list.filter';
import { CouponListModel } from '../models/coupon.model';
import { PaginatedResult } from '../../../shared/components/filter/models/paginated-result.model';

@Injectable()
export class CouponApiService {
  private readonly http = inject(HttpClient);

  public getList(filter: CouponListFilter): Observable<PaginatedResult<CouponListModel>> {
    return this.http.post<PaginatedResult<CouponListModel>>('bondcoupon/get/list', filter);
  }

  public import(ticker: string, csv: string): Observable<PaginatedResult<CouponListModel>> {
    return this.http.post<PaginatedResult<CouponListModel>>(`bondcoupon/import/${encodeURIComponent(ticker)}`, { csv });
  }
}
