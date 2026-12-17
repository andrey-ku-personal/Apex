import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { MetadataListFilter } from '../models/metadata-list.filter';
import { PaginatedResult } from '../components/filter/models/paginated-result.model';
import { MetadataListModel } from '../models/metadata-list.models';

@Injectable({ providedIn: 'root' })
export class MetadataListApiService {
  protected readonly http = inject(HttpClient);

  public getList(filter: MetadataListFilter): Observable<PaginatedResult<MetadataListModel>> {
    return this.http.post<PaginatedResult<MetadataListModel>>('metadata/get/list', filter);
  }
}
