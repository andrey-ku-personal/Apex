import { MetadataType } from "../../../../../../shared/enums/metadata-type";

export interface MetadataListModel {
  id: number;
  type: MetadataType;
  name: string;
}