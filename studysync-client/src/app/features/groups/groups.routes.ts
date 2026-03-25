import { Routes } from '@angular/router';

export const groupsRoutes: Routes = [
  {
    path: '',
    loadComponent: () =>
      import('./groups-list/groups-list.component').then(
        (m) => m.GroupsListComponent,
      ),
  },
];
