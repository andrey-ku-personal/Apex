import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { OperationListFilter } from '../interfaces/operation-list.filter';
import { OperationModel } from '../models/bond-operation.model';
import { PaginatedResult } from '../../../shared/components/filter/models/paginated-result.model';
import { BondOperationListViewModel } from '../models/bond-operation-list-view.model';

@Injectable()
export class OperationApiService {
  private readonly http = inject(HttpClient);

  public create(request: OperationModel): Observable<OperationModel> {
    return this.http.post<OperationModel>('bondoperation/create', request);
  }

  public update(id: number, request: OperationModel): Observable<OperationModel> {
    return this.http.put<OperationModel>(`bondoperation/update/${id}`, request);
  }

  public getList(filter: OperationListFilter): Observable<PaginatedResult<BondOperationListViewModel>> {
    return this.http.post<PaginatedResult<BondOperationListViewModel>>('bondoperation/get/list', filter);
  }
}
