import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';

const routes: Routes = [
  {
    path: 'capture',
    loadComponent: () =>
      import('./page/capture-view-page/capture-view-page.component').then(
        (x) => x.CaptureViewPageComponent
      )
  },
  {
    path: 'capture/:date',
    loadComponent: () =>
      import('./page/capture-view-page/capture-view-page.component').then(
        (x) => x.CaptureViewPageComponent
      )
  },
  {
    path: 'time-summary-day/:date',
    loadComponent: () =>
      import('./page/time-summary-day-page/time-summary-day-page.component').then(
        (x) => x.TimeSummaryDayPageComponent
      )
  },
  {
    path: 'time-summary-month',
    loadComponent: () =>
      import('./page/time-summary-month-page/time-summary-month-page.component').then(
        (x) => x.TimeSummaryMonthPageComponent
      )
  },
  {
    path: 'beta-expired',
    loadComponent: () =>
      import('./page/beta-expired-page/beta-expired-page.component').then(
        (x) => x.BetaExpiredPageComponent
      )
  },
  { path: '', redirectTo: '/capture', pathMatch: 'full' }
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule {}
