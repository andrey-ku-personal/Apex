import { ApplicationConfig, provideBrowserGlobalErrorListeners, signal } from '@angular/core';
import { provideRouter, withComponentInputBinding } from '@angular/router';
import { routes } from './app.routes';
import {
  provideTaiga,
  tuiButtonOptionsProvider,
  tuiNotificationOptionsProvider,
  tuiTextfieldOptionsProvider,
} from '@taiga-ui/core';
import { TUI_LANGUAGE } from '@taiga-ui/i18n';
import { TUI_ENGLISH_LANGUAGE } from '@taiga-ui/i18n/languages/english';
import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { apiInterceptor } from './shared/interceptors/api.interceptor';

export const appConfig: ApplicationConfig = {
  providers: [
    provideTaiga(),
    provideBrowserGlobalErrorListeners(),
    provideRouter(routes, withComponentInputBinding()),
    { provide: TUI_LANGUAGE, useFactory: () => signal(TUI_ENGLISH_LANGUAGE) },
    tuiNotificationOptionsProvider({ block: 'end', inline: 'start' }),
    tuiButtonOptionsProvider({ size: 'm' }),
    tuiTextfieldOptionsProvider({ size: signal('m') }),
    provideHttpClient(withInterceptors([apiInterceptor]))
  ],
};
