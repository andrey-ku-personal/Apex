import { MetadataModel } from '../../../shared/models/metadata.model';

export interface IssuerModel {
  id: number;
  name: string;
  sector: MetadataModel | null;
  subSector: MetadataModel | null;
  riskRating: MetadataModel | null;
  trustLevel: MetadataModel | null;
  legalForm: MetadataModel | null;
}
