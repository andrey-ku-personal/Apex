import { Routes } from '@angular/router';
import { IssuerPage } from './features/issuer/components/issuer-page/issuer-page';
import { IssuerFormPage } from './features/issuer/components/issuer-form-page/issuer-form-page';
import { BondPage } from './features/bond/components/bond-page/bond-page';
import { BondFormPage } from './features/bond/components/bond-form-page/bond-form-page';
import { MetadataPage } from './features/metadata/components/metadata-page/metadata-page';

export const routes: Routes = [
  { path: 'metadata', component: MetadataPage },
  { path: 'issuer', component: IssuerPage },
  { path: 'issuer/create', component: IssuerFormPage },
  { path: 'issuer/edit/:id', component: IssuerFormPage },
  { path: 'bond', component: BondPage },
  { path: 'bond/create', component: BondFormPage },
  { path: 'bond/edit/:ticker', component: BondFormPage },
];
