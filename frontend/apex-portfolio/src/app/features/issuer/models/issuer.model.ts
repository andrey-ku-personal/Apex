import { MetadataModel } from '../../../shared/models/metadata.model';

export interface IssuerModel {
  id: number;
  name: string;
  sector: MetadataModel | null;
  rating: MetadataModel | null;
}
