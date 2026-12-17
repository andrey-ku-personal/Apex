import { MetadataType } from '../enums/metadata-type';

export interface MetadataModel {
  id: number;
  type: MetadataType;
  name: string;
  data?: string | null;
}
