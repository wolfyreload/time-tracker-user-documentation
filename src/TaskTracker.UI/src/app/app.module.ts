import { NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';
import { AppRoutingModule } from './app-routing.module';
import { AppComponent } from './app.component';
import { ApiModule } from '../modules/client-api/api.module';
import { environment } from '../environments/environment';
import { CaptureViewPageComponent } from './page/capture-view-page/capture-view-page.component';
import { HttpClientModule } from '@angular/common/http';
import { CapturePreviewComponentComponent } from './components/capture-preview-component/capture-preview-component.component';
import { CaptureTaskViewComponent } from './components/capture-task-view/capture-task-view.component';

@NgModule({
  declarations: [
    AppComponent,
    CaptureViewPageComponent,
    CapturePreviewComponentComponent,
    CaptureTaskViewComponent
  ],
  imports: [
    BrowserModule,
    AppRoutingModule,
    ApiModule.forRoot({ rootUrl: environment.baseUrl }),
    HttpClientModule
  ],
  providers: [],
  bootstrap: [AppComponent]
})
export class AppModule {}
