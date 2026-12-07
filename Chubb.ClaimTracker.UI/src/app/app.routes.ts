import { Routes } from '@angular/router';

export const routes: Routes = [
  {
    path: '',
    redirectTo: 'adjuster',
    pathMatch: 'full'
  },
  {
    path: 'adjuster',
    loadComponent: () =>
      import('./features/adjuster/claim-management/claim-management.component')
        .then(m => m.ClaimManagementComponent)
  },
  {
    path: 'customer',
    loadComponent: () =>
      import('./features/customer/claim-tracking/claim-tracking.component')
        .then(m => m.ClaimTrackingComponent)
  },
  {
    path: '**',
    redirectTo: 'adjuster'
  }
];