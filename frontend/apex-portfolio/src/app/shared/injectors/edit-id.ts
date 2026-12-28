import { Injector, InjectionToken } from '@angular/core';

export const EDIT_ID = new InjectionToken<number>('EDIT_ID');

export function editDialogInjector(id: number, parent: Injector): Injector {
  return Injector.create({
    providers: [{ provide: EDIT_ID, useValue: id }],
    parent,
  });
}
