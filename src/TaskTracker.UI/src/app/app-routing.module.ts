import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { CaptureViewPageComponent } from './page/capture-view-page/capture-view-page.component';
import { ExportTimePageComponent } from './page/export-time-page/export-time-page.component';

const routes: Routes = [
  { path: 'capture', component: CaptureViewPageComponent },
  { path: 'capture/:date', component: CaptureViewPageComponent },
  { path: 'export/:date', component: ExportTimePageComponent },
  { path: '', redirectTo: '/capture', pathMatch: 'full' }
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule {}
