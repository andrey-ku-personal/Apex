import { HttpInterceptorFn } from '@angular/common/http';
import { environment } from '../../../environments/environment';

export const apiInterceptor: HttpInterceptorFn = (request, next) => {
  const path = request.url.replace(/^\/+/, '');

  const apiReq = request.url.startsWith('http')
    ? request
    : request.clone({ url: `${environment.apiUrl}${path}` });

  return next(apiReq);
};