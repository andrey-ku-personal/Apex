import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { IssuerRefModel } from '../models/issuer-ref.model';
import { PaginationFilter } from '../components/filter/models/pagination-filter.model';
import { PaginatedResult } from '../components/filter/models/paginated-result.model';

@Injectable({ providedIn: 'root' })
export class IssuerListApiService {
  protected readonly http = inject(HttpClient);

  public getList(filter: PaginationFilter): Observable<PaginatedResult<IssuerRefModel>> {
    return this.http.post<PaginatedResult<IssuerRefModel>>('issuer/get/list', filter);
  }
}
