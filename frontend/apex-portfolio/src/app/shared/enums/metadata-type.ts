import { OptionModel } from '../models/option.model';

export enum MetadataType {
  Currency = 'Currency',
  PaymentFrequency = 'PaymentFrequency',
  Sector = 'Sector',
  Rating = 'Rating',
  Broker = 'Broker',
}

export const METADATA_TYPE_OPTIONS: OptionModel[] = [
  { value: MetadataType.Currency, label: 'Валюта' },
  { value: MetadataType.PaymentFrequency, label: 'Частота выплат' },
  { value: MetadataType.Sector, label: 'Сектор' },
  { value: MetadataType.Rating, label: 'Рейтинг' },
  { value: MetadataType.Broker, label: 'Брокер' },
];

export const METADATA_DATA_SECTION_TYPES: ReadonlySet<MetadataType> = new Set([MetadataType.Broker]);