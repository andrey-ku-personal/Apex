import { ChangeDetectionStrategy, Component } from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';
import { MenuItem } from './models/menu-item.model';

type MenuConfig = Record<string, MenuItem[]>;

@Component({
  selector: 'app-side-menu',
  imports: [RouterLink, RouterLinkActive],
  templateUrl: './side-menu.html',
  styleUrl: './side-menu.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class SideMenu {
  protected readonly menuConfig: MenuConfig = {
    'Reference data': [
      { label: 'Metadata', route: '/metadata', icon: 'storage' },
      { label: 'Issuers', route: '/issuer', icon: 'domain' },
    ],
    'Portfolio': [
      { label: 'Bonds', route: '/bond', icon: 'trending_up' },
      { label: 'Operations', route: '/operation', icon: 'swap_horiz' },
    ],
  };

  protected readonly sections = Object.entries(this.menuConfig);
}