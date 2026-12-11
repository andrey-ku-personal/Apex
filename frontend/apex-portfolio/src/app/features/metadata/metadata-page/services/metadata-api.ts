import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { MetadataModel } from '../components/metadata-form/models/metadata.model';
import { MetadataType } from '../../../../shared/enums/metadata-type';

export interface MetadataCreateRequest {
  type: MetadataType;
  name: string;
}

@Injectable()
export class MetadataApiService {
  private readonly http = inject(HttpClient);

  public create(request: MetadataCreateRequest): Observable<MetadataModel> {
    return this.http.post<MetadataModel>('metadata/create', request);
  }
}