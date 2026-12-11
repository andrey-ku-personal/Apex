import { Component, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { TuiRoot } from '@taiga-ui/core';
import { SideMenu } from './features/side-menu/side-menu';
import { HeaderMainPage } from './features/header/header-main-page/header-main-page';

@Component({
  imports: [RouterOutlet, TuiRoot, SideMenu, HeaderMainPage, TuiRoot],
  selector: 'app-root',
  styleUrl: './app.scss',
  templateUrl: './app.html',
})
export class App {}
