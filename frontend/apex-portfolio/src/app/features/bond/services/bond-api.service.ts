import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { BondListFilter } from '../interfaces/bond-list.filter';
import { BondModel } from '../models/bond.model';
import { PaginatedResult } from '../../../shared/components/filter/models/paginated-result.model';
import { BondListViewModel } from '../models/bond-list-view.model';

@Injectable()
export class BondApiService {
  private readonly http = inject(HttpClient);

  public get(ticker: string): Observable<BondModel> {
    return this.http.get<BondModel>(`bond/get/${encodeURIComponent(ticker)}`);
  }

  public create(request: BondModel): Observable<BondModel> {
    return this.http.post<BondModel>('bond/create', request);
  }

  public update(ticker: string, request: BondModel): Observable<BondModel> {
    return this.http.put<BondModel>(`bond/update/${encodeURIComponent(ticker)}`, request);
  }

  public delete(ticker: string): Observable<void> {
    return this.http.delete<void>(`bond/delete/${encodeURIComponent(ticker)}`);
  }

  public getList(filter: BondListFilter): Observable<PaginatedResult<BondListViewModel>> {
    return this.http.post<PaginatedResult<BondListViewModel>>('bond/get/list', filter);
  }
}
