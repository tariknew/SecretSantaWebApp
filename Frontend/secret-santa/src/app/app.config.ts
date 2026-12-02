import {
  type ApplicationConfig,
  provideBrowserGlobalErrorListeners,
  importProvidersFrom,
  inject,
} from '@angular/core';
import { provideRouter } from '@angular/router';
import { routes } from './app.routes';
import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { NgbModule } from '@ng-bootstrap/ng-bootstrap';
import { AuthRepository } from './domain/repositories/auth.repository';
import { LoginUseCase } from './application/use-cases/login';
import { HttpAuthRepository } from './infrastructure/repositories/http-auth.repository';
import { authInterceptor } from './shared/utilities/auth.interceptor';

export const appConfig: ApplicationConfig = {
  providers: [
    provideBrowserGlobalErrorListeners(),
    provideRouter(routes),
    importProvidersFrom(NgbModule),
    provideHttpClient(withInterceptors([authInterceptor])),
    { provide: AuthRepository, useClass: HttpAuthRepository },
    {
      provide: LoginUseCase,
      useFactory: () => new LoginUseCase(inject(AuthRepository)),
    },
  ],
};
