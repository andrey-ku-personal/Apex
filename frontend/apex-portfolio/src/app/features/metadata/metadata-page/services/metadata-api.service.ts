import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { MetadataModel } from '../../../../shared/models/metadata.model';
import { MetadataCreateRequest } from '../interfaces/metadata-create-request.interface';
import { MetadataReorderRequest } from '../interfaces/metadata-reorder-request.interface';
import { MetadataListApiService } from '../../../../shared/services/metadata-list-api.service';

@Injectable()
export class MetadataApiService extends MetadataListApiService {
  public get(id: number): Observable<MetadataModel> {
    return this.http.get<MetadataModel>(`metadata/get/${id}`);
  }

  public create(request: MetadataCreateRequest): Observable<MetadataModel> {
    return this.http.post<MetadataModel>('metadata/create', request);
  }

  public update(id: number, request: MetadataModel): Observable<MetadataModel> {
    return this.http.put<MetadataModel>(`metadata/update/${id}`, request);
  }

  public reorder(request: MetadataReorderRequest): Observable<void> {
    return this.http.put<void>('metadata/reorder', request);
  }

  public delete(id: number): Observable<void> {
    return this.http.delete<void>(`metadata/delete/${id}`);
  }
}
