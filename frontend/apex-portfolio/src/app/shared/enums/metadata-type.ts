import { OptionModel } from '../models/option.model';

export enum MetadataType {
  Currency = 'Currency',
  PaymentFrequency = 'PaymentFrequency',
  Sector = 'Sector',
  Rating = 'Rating',
  Broker = 'Broker',
}

export const METADATA_TYPE_OPTIONS: OptionModel[] = [
  { value: MetadataType.Currency, label: 'Currency' },
  { value: MetadataType.PaymentFrequency, label: 'Payment frequency' },
  { value: MetadataType.Sector, label: 'Sector' },
  { value: MetadataType.Rating, label: 'Rating' },
  { value: MetadataType.Broker, label: 'Broker' },
];

export const METADATA_DATA_SECTION_TYPES: ReadonlySet<MetadataType> = new Set([MetadataType.Broker]);