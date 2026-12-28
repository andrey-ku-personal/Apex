import { InjectionToken, Injector } from '@angular/core';

export const COUPON_TICKER = new InjectionToken<string>('COUPON_TICKER');

export function bondCouponTickerInjector(ticker: string, parent: Injector): Injector {
  return Injector.create({
    providers: [{ provide: COUPON_TICKER, useValue: ticker }],
    parent,
  });
}
