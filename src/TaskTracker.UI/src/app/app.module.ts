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
import { BrowserAnimationsModule } from '@angular/platform-browser/animations';
import { CardModule } from 'primeng/card';
import { CaptureTimeComponent } from './components/capture-time/capture-time.component';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { InputTextModule } from 'primeng/inputtext';
import { InputTextareaModule } from 'primeng/inputtextarea';
import { ButtonModule } from 'primeng/button';
import { DropdownModule } from 'primeng/dropdown';
import { ExportTimePageComponent } from './page/export-time-page/export-time-page.component';
import { TableModule } from 'primeng/table';
import { CalendarModule } from 'primeng/calendar';
import { ToolbarModule } from 'primeng/toolbar';

@NgModule({
  declarations: [
    AppComponent,
    CaptureViewPageComponent,
    CapturePreviewComponentComponent,
    CaptureTaskViewComponent,
    CaptureTimeComponent,
    ExportTimePageComponent
  ],
  imports: [
    BrowserModule,
    BrowserAnimationsModule,
    AppRoutingModule,
    ApiModule.forRoot({ rootUrl: environment.baseUrl }),
    HttpClientModule,
    CardModule,
    ReactiveFormsModule,
    InputTextModule,
    InputTextareaModule,
    ButtonModule,
    DropdownModule,
    TableModule,
    CalendarModule,
    FormsModule,
    ToolbarModule
  ],
  providers: [],
  bootstrap: [AppComponent]
})
export class AppModule {}
