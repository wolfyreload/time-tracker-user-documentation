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
    path: 'export/:date',
    loadComponent: () =>
      import('./page/export-time-page/export-time-page.component').then(
        (x) => x.ExportTimePageComponent
      )
  },
  { path: '', redirectTo: '/capture', pathMatch: 'full' }
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule {}
