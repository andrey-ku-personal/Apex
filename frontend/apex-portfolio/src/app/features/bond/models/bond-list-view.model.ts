import { MetadataModel } from '../../../shared/models/metadata.model';
import { IssuerRefModel } from '../../../shared/models/issuer-ref.model';

export interface BondListViewModel {
  ticker: string;
  issuer: IssuerRefModel;
  sector: MetadataModel | null;
  creditRating: MetadataModel | null;
  currency: MetadataModel;
  paymentFrequency: MetadataModel;
  rate: number;
  maturityDate: string;
}
