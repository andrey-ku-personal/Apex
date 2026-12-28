import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { CouponListFilter } from '../interfaces/coupon-list.filter';
import { BondCouponListModel } from '../models/bond-coupon.model';
import { PaginatedResult } from '../../../shared/components/filter/models/paginated-result.model';

@Injectable()
export class CouponApiService {
  private readonly http = inject(HttpClient);

  public getList(filter: CouponListFilter): Observable<PaginatedResult<BondCouponListModel>> {
    return this.http.post<PaginatedResult<BondCouponListModel>>('bondcoupon/get/list', filter);
  }

  public import(ticker: string, csv: string): Observable<PaginatedResult<BondCouponListModel>> {
    return this.http.post<PaginatedResult<BondCouponListModel>>(`bondcoupon/import/${encodeURIComponent(ticker)}`, { csv });
  }
}
