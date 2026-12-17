import { MetadataType } from '../../../../shared/enums/metadata-type';

export interface MetadataCreateRequest {
  type: MetadataType;
  name: string;
  data?: string | null;
}
