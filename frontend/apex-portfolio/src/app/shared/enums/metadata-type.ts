import { OptionModel } from '../models/option.model';

export enum MetadataType {
  Currency = 'Currency',
  PaymentFrequency = 'PaymentFrequency',
  Sector = 'Sector',
  Rating = 'Rating',
  Market = 'Market',
}

export const METADATA_TYPE_OPTIONS: OptionModel[] = [
  { value: MetadataType.Currency, label: 'Валюта' },
  { value: MetadataType.PaymentFrequency, label: 'Частота выплат' },
  { value: MetadataType.Sector, label: 'Сектор' },
  { value: MetadataType.Rating, label: 'Рейтинг' },
  { value: MetadataType.Market, label: 'Рынок' },
];