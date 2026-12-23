import { Component, computed, input, output } from '@angular/core';
import { CdkDrag, CdkDragDrop, CdkDragHandle, CdkDropList, moveItemInArray } from '@angular/cdk/drag-drop';
import { MetadataListModel } from '../../../../../shared/models/metadata-list.models';
import { TuiButton, TuiIcon, TuiLoader } from '@taiga-ui/core';
import { METADATA_TYPE_OPTIONS, MetadataType } from '../../../../../shared/enums/metadata-type';

@Component({
  imports: [TuiButton, TuiIcon, TuiLoader, CdkDropList, CdkDrag, CdkDragHandle],
  selector: 'app-metadata-list-table',
  styleUrl: './metadata-list-table.scss',
  templateUrl: './metadata-list-table.html',
})
export class MetadataListTable {
  public readonly rows = input.required<MetadataListModel[]>();
  public readonly loading = input(false);

  public readonly editRow = output<MetadataListModel>();
  public readonly deleteRow = output<MetadataListModel>();
  public readonly rowsReorder = output<MetadataListModel[]>();

  protected readonly singleType = computed(() => new Set(this.rows().map((row) => row.type)).size <= 1);

  private readonly typeLabels = new Map(
    METADATA_TYPE_OPTIONS.map((option) => [option.value as MetadataType, option.label]),
  );

  protected typeLabel(type: MetadataType): string {
    return this.typeLabels.get(type) ?? type;
  }

  protected onRowClick(row: MetadataListModel): void {
    this.editRow.emit(row);
  }

  protected onDeleteClick(event: Event, row: MetadataListModel): void {
    event.stopPropagation();
    this.deleteRow.emit(row);
  }

  protected onDrop(event: CdkDragDrop<MetadataListModel[]>): void {
    if (event.previousIndex === event.currentIndex) {
      return;
    }

    const reordered = [...event.container.data];
    moveItemInArray(reordered, event.previousIndex, event.currentIndex);
    this.rowsReorder.emit(reordered);
  }
}
