import { Component, input } from '@angular/core';

@Component({
  imports: [],
  selector: 'app-title-page',
  styleUrl: './title-page.scss',
  templateUrl: './title-page.html',
})
export class TitlePage {
  public title = input<string>('');
  public description = input<string>('');
}
