import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { IssuerListFilter } from '../interfaces/issuer-list.filter';
import { IssuerModel } from '../models/issuer.model';
import { PaginatedResult } from '../../../shared/components/filter/models/paginated-result.model';

@Injectable()
export class IssuerApiService {
  private readonly http = inject(HttpClient);

  public get(id: number): Observable<IssuerModel> {
    return this.http.get<IssuerModel>(`issuer/get/${id}`);
  }

  public create(request: IssuerModel): Observable<IssuerModel> {
    return this.http.post<IssuerModel>('issuer/create', request);
  }

  public update(id: number, request: IssuerModel): Observable<IssuerModel> {
    return this.http.put<IssuerModel>(`issuer/update/${id}`, request);
  }

  public getList(filter: IssuerListFilter): Observable<PaginatedResult<IssuerModel>> {
    return this.http.post<PaginatedResult<IssuerModel>>('issuer/get/list', filter);
  }

  public delete(id: number): Observable<void> {
    return this.http.delete<void>(`issuer/delete/${id}`);
  }
}
