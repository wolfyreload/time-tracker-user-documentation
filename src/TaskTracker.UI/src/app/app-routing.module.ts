import { Component, NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { CaptureViewPageComponent } from './page/capture-view-page/capture-view-page.component';

const routes: Routes = [
  { path: 'capture', component: CaptureViewPageComponent },
  { path: 'capture/:date', component: CaptureViewPageComponent },
  { path: '', redirectTo: '/capture', pathMatch: 'full' }
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule {}
