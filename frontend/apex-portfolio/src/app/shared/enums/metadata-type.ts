import { OptionModel } from '../models/option.model';

export enum MetadataType {
  Currency = 'Currency',
  PaymentFrequency = 'PaymentFrequency',
  Sector = 'Sector',
  CreditRating = 'CreditRating',
  Broker = 'Broker',
  SubSector = 'SubSector',
  TrustRating = 'TrustRating',
  LegalForm = 'LegalForm',
}

export const METADATA_TYPE_OPTIONS: OptionModel[] = [
  { value: MetadataType.Currency, label: 'Currency' },
  { value: MetadataType.PaymentFrequency, label: 'Payment frequency' },
  { value: MetadataType.Sector, label: 'Sector' },
  { value: MetadataType.SubSector, label: 'Sub-sector' },
  { value: MetadataType.CreditRating, label: 'Credit rating' },
  { value: MetadataType.TrustRating, label: 'Trust rating' },
  { value: MetadataType.LegalForm, label: 'Legal form' },
  { value: MetadataType.Broker, label: 'Broker' },
];

export const METADATA_DATA_SECTION_TYPES: ReadonlySet<MetadataType> = new Set([MetadataType.Broker]);
