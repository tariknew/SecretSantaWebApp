import type { Routes } from '@angular/router';
import { requireRole } from './shared/utilities/require-role';
import { SecretSantaRepository } from './domain/repositories/secret-santa.repository';
import { HttpSecretSantaRepository } from './infrastructure/repositories/http-secret-santa.repository';
import { SecretSantaUseCase } from './application/use-cases/secret-santa';
import { inject } from '@angular/core';

export const routes: Routes = [
  { path: '', pathMatch: 'full', redirectTo: 'secret-santa/login' },
  {
    path: 'secret-santa/login',
    loadComponent: () =>
      import('./presentation/pages/login/login').then(({ Login }) => Login),
  },
  {
    path: 'secret-santa',
    canActivate: [requireRole('Administrator')],
    loadChildren: () =>
      import('./secret-santa.routes').then(
        ({ SECRET_SANTA_ROUTES }) => SECRET_SANTA_ROUTES,
      ),
  },
{
  path: 'secret-santa/employee/dashboard',
  canActivate: [requireRole('Employee')],
  providers: [
      {
        provide: SecretSantaRepository,
        useClass: HttpSecretSantaRepository,
      },
      {
        provide: SecretSantaUseCase,
        useFactory: () =>
          new SecretSantaUseCase(inject(SecretSantaRepository)),
      },
    ],
  loadComponent: () =>
    import('./presentation/components/secret-santa-layout/secret-santa-layout').then(
      ({ SecretSantaLayout }) => SecretSantaLayout,
    ),
  children: [
    {
      path: '',
      loadComponent: () =>
        import('./presentation/pages/employee/dashboard/dashboard').then(
          ({ Dashboard }) => Dashboard,
        ),
    },
  ],
},
];