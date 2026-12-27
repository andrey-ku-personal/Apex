import { ChangeDetectionStrategy, Component, input, output } from '@angular/core';
import { CdkDrag, CdkDragDrop, CdkDragHandle, CdkDropList, moveItemInArray } from '@angular/cdk/drag-drop';
import { MetadataListModel } from '../../../../../shared/models/metadata-list.models';
import { TuiButton, TuiIcon } from '@taiga-ui/core';

@Component({
  imports: [TuiButton, TuiIcon, CdkDropList, CdkDrag, CdkDragHandle],
  selector: 'app-metadata-type-card',
  styleUrl: './metadata-type-card.scss',
  templateUrl: './metadata-type-card.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class MetadataTypeCard {
  public readonly label = input.required<string>();
  public readonly rows = input.required<MetadataListModel[]>();

  public readonly addRow = output<void>();
  public readonly editRow = output<MetadataListModel>();
  public readonly deleteRow = output<MetadataListModel>();
  public readonly rowsReorder = output<MetadataListModel[]>();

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
