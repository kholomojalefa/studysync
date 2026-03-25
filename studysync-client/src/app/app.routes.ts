import { Routes } from '@angular/router';
import { authGuard } from './core/guards/auth.guard';

export const routes: Routes = [
  {
    path: 'auth',
    loadChildren: () =>
      import('./features/auth/auth.routes').then((m) => m.authRoutes),
  },
  {
    path: 'groups',
    loadChildren: () =>
      import('./features/groups/groups.routes').then((m) => m.groupsRoutes),
    canActivate: [authGuard],
  },
  {
    path: '',
    redirectTo: 'groups',
    pathMatch: 'full',
  },
];
