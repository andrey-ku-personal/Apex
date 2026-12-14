import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { MetadataType } from '../../../../../../shared/enums/metadata-type';
import { MetadataModel } from '../models/metadata.model';

export interface MetadataCreateRequest {
  type: MetadataType;
  name: string;
}

@Injectable()
export class FormApiService {
  private readonly http = inject(HttpClient);

  public create(request: MetadataCreateRequest): Observable<MetadataModel> {
    return this.http.post<MetadataModel>('metadata/create', request);
  }
}