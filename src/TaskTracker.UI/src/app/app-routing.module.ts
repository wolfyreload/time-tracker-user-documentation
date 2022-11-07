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
    path: 'time-summary/:date',
    loadComponent: () =>
      import('./page/time-summary-page/time-summary-page.component').then(
        (x) => x.TimeSummaryPageComponent
      )
  },
  { path: '', redirectTo: '/capture', pathMatch: 'full' }
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule {}
