import { MetadataModel } from '../../../shared/models/metadata.model';
import { IssuerRefModel } from '../../../shared/models/issuer-ref.model';

export interface BondModel {
  ticker: string;
  issuer: IssuerRefModel | null;
  currencyId: number;
  paymentFrequencyId: number;
  indexCurrencyId: number | null;
  indexCurrencyRate: number | null;
  placementDate: string;
  maturityDate: string;
  paymentDay: number;
  parPrice: number;
  rate: number;
  isRefinancingLinked: boolean;
}