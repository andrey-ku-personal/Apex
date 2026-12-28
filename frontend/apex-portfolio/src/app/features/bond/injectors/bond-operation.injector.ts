import { InjectionToken, Injector } from '@angular/core';
import { BondOperationModel } from '../models/bond-operation.model';

export const OPERATION_BOND = new InjectionToken<BondOperationModel>('OPERATION_BOND');

export function bondOperationDialogInjector(bond: BondOperationModel, parent: Injector): Injector {
  return Injector.create({
    providers: [{ provide: OPERATION_BOND, useValue: bond }],
    parent,
  });
}
