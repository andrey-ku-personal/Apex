import { ChangeDetectionStrategy, Component, inject, INJECTOR } from '@angular/core';
import { TitlePage } from '../../../shared/components/title/title-page/title-page';
import { PolymorpheusComponent } from '@taiga-ui/polymorpheus';
import { TuiButton, TuiDialogService, TuiInput } from '@taiga-ui/core';
import { MetadataForm } from './components/metadata-form/metadata-form';
import { MetadataApiService } from './services/metadata-api';

@Component({
  imports: [TitlePage, TuiButton, TuiInput],
  providers: [MetadataApiService],
  selector: 'app-metadata-page',
  styleUrl: './metadata-page.scss',
  templateUrl: './metadata-page.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class MetadataPage {
  private readonly dialogs = inject(TuiDialogService);
  private readonly injector = inject(INJECTOR);

  protected openCreate(): void {
    this.dialogs
      .open(new PolymorpheusComponent(MetadataForm, this.injector), {
        size: 'm'
      })
      .subscribe((result) => {});
  }
}
