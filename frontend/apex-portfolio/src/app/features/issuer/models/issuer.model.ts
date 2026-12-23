import { MetadataModel } from '../../../shared/models/metadata.model';

export interface IssuerModel {
  id: number;
  name: string;
  sector: MetadataModel | null;
  subSector: MetadataModel | null;
  creditRating: MetadataModel | null;
  trustRating: MetadataModel | null;
  legalForm: MetadataModel | null;
}
