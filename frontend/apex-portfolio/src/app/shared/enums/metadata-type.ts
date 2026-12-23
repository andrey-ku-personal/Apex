import { OptionModel } from '../models/option.model';

export enum MetadataType {
  Currency = 'Currency',
  PaymentFrequency = 'PaymentFrequency',
  Sector = 'Sector',
  RiskRating = 'RiskRating',
  Broker = 'Broker',
  SubSector = 'SubSector',
  TrustLevel = 'TrustLevel',
  LegalForm = 'LegalForm',
}

export const METADATA_TYPE_OPTIONS: OptionModel[] = [
  { value: MetadataType.Currency, label: 'Currency' },
  { value: MetadataType.PaymentFrequency, label: 'Payment frequency' },
  { value: MetadataType.Sector, label: 'Sector' },
  { value: MetadataType.SubSector, label: 'Sub-sector' },
  { value: MetadataType.RiskRating, label: 'Risk rating' },
  { value: MetadataType.TrustLevel, label: 'Trust level' },
  { value: MetadataType.LegalForm, label: 'Legal form' },
  { value: MetadataType.Broker, label: 'Broker' },
];
