import { ApplicationConfig, provideBrowserGlobalErrorListeners } from '@angular/core';
import { provideRouter } from '@angular/router';
import { routes } from './app.routes';
import { TUI_LANGUAGE } from '@taiga-ui/i18n';
import { TUI_RUSSIAN_LANGUAGE } from '@taiga-ui/i18n/languages/russian';

export const appConfig: ApplicationConfig = {
  providers: [
    provideBrowserGlobalErrorListeners(),
    provideRouter(routes),
    { provide: TUI_LANGUAGE, useValue: TUI_RUSSIAN_LANGUAGE },
  ]
};
