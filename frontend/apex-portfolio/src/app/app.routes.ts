import { Routes } from '@angular/router';
import { MetadataPage } from './features/metadata/metadata-page/metadata-page';
import { IssuerPage } from './features/issuer/issuer-page/issuer-page';
import { IssuerFormPage } from './features/issuer/issuer-form-page/issuer-form-page';
import { BondPage } from './features/bond/bond-page/bond-page';
import { BondFormPage } from './features/bond/bond-form-page/bond-form-page';
import { OperationPage } from './features/bond/operation-page/operation-page';

export const routes: Routes = [
  { path: 'metadata', component: MetadataPage },
  { path: 'issuer', component: IssuerPage },
  { path: 'issuer/create', component: IssuerFormPage },
  { path: 'issuer/edit/:id', component: IssuerFormPage },
  { path: 'bond', component: BondPage },
  { path: 'bond/create', component: BondFormPage },
  { path: 'bond/edit/:ticker', component: BondFormPage },
  { path: 'operation', component: OperationPage },
];
