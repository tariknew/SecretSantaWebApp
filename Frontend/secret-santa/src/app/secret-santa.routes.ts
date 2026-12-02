import { inject } from '@angular/core';
import type { Routes } from '@angular/router';
import { SecretSantaUseCase } from './application/use-cases/secret-santa';
import { SecretSantaRepository } from './domain/repositories/secret-santa.repository';
import { HttpSecretSantaRepository } from './infrastructure/repositories/http-secret-santa.repository';
import { SecretSantaLayout } from './presentation/components/secret-santa-layout/secret-santa-layout';

export const SECRET_SANTA_ROUTES: Routes = [
  {
    path: '',
    component: SecretSantaLayout,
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
    children: [
      {
        path: '',
        pathMatch: 'full',
        redirectTo: 'admin/dashboard',
      },
      {
        path: 'admin/dashboard',
        loadComponent: () =>
          import('./presentation/pages/administrator/dashboard/dashboard').then(
            ({ Dashboard }) => Dashboard,
          ),
      },
      {
        path: 'admin/pairs-list',
        loadComponent: () =>
          import('./presentation/pages/administrator/secret-santa-pairs-list/secret-santa-pairs-list').then(
            ({ SecretSantaPairs }) => SecretSantaPairs,
          ),
      },
      {
        path: 'admin/generate-pairs',
        loadComponent: () =>
          import('./presentation/pages/administrator/generate-secret-santa-pairs/generate-secret-santa-pairs').then(
            ({ GenerateSecretSantaPairs }) => GenerateSecretSantaPairs,
          ),
      },
    ],
  },
];