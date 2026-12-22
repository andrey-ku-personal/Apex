import { InjectionToken, Injector } from '@angular/core';
import { OperationBondModel } from '../../../models/operation.model';

export const OPERATION_BOND = new InjectionToken<OperationBondModel>('OPERATION_BOND');

export function operationDialogInjector(bond: OperationBondModel, parent: Injector): Injector {
  return Injector.create({
    providers: [{ provide: OPERATION_BOND, useValue: bond }],
    parent,
  });
}
