import { Routes } from '@angular/router';

export const routes: Routes = [
  {
    path: '',
    redirectTo: 'dashboard',
    pathMatch: 'full',
  },
  {
    path: 'dashboard',
    loadComponent: () =>
      import('./features/dashboard/pages/dashboard-page.component').then(
        (m) => m.DashboardPageComponent
      ),
  },
  // Add more feature routes here following the same pattern:
  // {
  //   path: 'feature-name',
  //   loadComponent: () =>
  //     import('./features/feature-name/pages/feature-page.component').then(
  //       (m) => m.FeaturePageComponent
  //     ),
  // },
  {
    path: '**',
    redirectTo: 'dashboard',
  },
];
