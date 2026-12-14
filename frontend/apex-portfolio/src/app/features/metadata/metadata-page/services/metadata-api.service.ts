import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { MetadataListFilter } from '../interfaces/metadata-list.filter';
import { MetadataModel } from '../components/metadata-form/models/metadata.model';
import { PaginatedResult } from '../../../../shared/components/filter/models/paginated-result.model';
import { MetadataListModel } from '../components/metadata-list-table/models/metadata-list.models';
import { MetadataCreateRequest } from '../interfaces/metadata-create-request.inteface';
import { MetadataReorderRequest } from '../interfaces/metadata-reorder-request.interface';

@Injectable()
export class MetadataApiService {
  private readonly http = inject(HttpClient);

  public get(id: number): Observable<MetadataModel> {
    return this.http.get<MetadataModel>(`metadata/get/${id}`);
  }

  public create(request: MetadataCreateRequest): Observable<MetadataModel> {
    return this.http.post<MetadataModel>('metadata/create', request);
  }

  public update(id: number, request: MetadataModel): Observable<MetadataModel> {
    return this.http.put<MetadataModel>(`metadata/update/${id}`, request);
  }

  public getList(filter: MetadataListFilter): Observable<PaginatedResult<MetadataListModel>> {
    return this.http.post<PaginatedResult<MetadataListModel>>('metadata/get/list', filter);
  }

  public reorder(request: MetadataReorderRequest): Observable<void> {
    return this.http.put<void>('metadata/reorder', request);
  }

  public delete(id: number): Observable<void> {
    return this.http.delete<void>(`metadata/delete/${id}`);
  }
}