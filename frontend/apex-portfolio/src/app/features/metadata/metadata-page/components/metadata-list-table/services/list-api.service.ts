import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { MetadataType } from '../../../../../../shared/enums/metadata-type';
import { MetadataListFilter } from '../../../interfaces/metadata-list.filter';
import { MetadataListModel } from '../models/metadata-list.models';
import { PaginatedResult } from '../../../../../../shared/components/filter/models/paginated-result.model';

export interface MetadataCreateRequest {
  type: MetadataType;
  name: string;
}

export interface MetadataReorderRequest {
  metadataList: MetadataListModel[];
}

@Injectable()
export class ListApiService {
  private readonly http = inject(HttpClient);

  public getList(filter: MetadataListFilter): Observable<PaginatedResult<MetadataListModel>> {
    return this.http.post<PaginatedResult<MetadataListModel>>('metadata/get/list', filter);
  }

  public reorder(request: MetadataReorderRequest): Observable<void> {
    return this.http.put<void>('metadata/reorder', request);
  }
}