import { NgModule, Provider } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';
import { CommonModule } from '@angular/common';
import { AppRoutingModule } from './app-routing.module';
import { AppComponent } from './app.component';
import { ApiModule } from '../modules/client-api/api.module';
import { environment } from '../environments/environment';
import { ConfirmationService, MessageService } from '@openng/optimus-ui/api';
import {
  HTTP_INTERCEPTORS,
  provideHttpClient,
  withInterceptorsFromDi,
  withXhr
} from '@angular/common/http';
import { ErrorInterceptor } from './services/error.interceptor';
import { provideOptimus } from '@openng/optimus-ui/config';
import Aura from '@openng/optimus-ui-themes/aura';
import { ToastModule } from '@openng/optimus-ui/toast';

export const ERROR_INTERCEPTOR: Provider = {
  provide: HTTP_INTERCEPTORS,
  useClass: ErrorInterceptor,
  multi: true
};
@NgModule({
  declarations: [AppComponent],
  imports: [
    BrowserModule,
    CommonModule,
    AppRoutingModule,
    ToastModule,
    ApiModule.forRoot({ rootUrl: environment.baseUrl })
  ],
  providers: [
    ConfirmationService,
    MessageService,
    ERROR_INTERCEPTOR,
    provideHttpClient(withXhr(), withInterceptorsFromDi()),
    provideOptimus({
      theme: {
        preset: Aura,
        options: {
          darkModeSelector: '.app-dark'
        }
      }
    })
  ],
  exports: [],
  bootstrap: [AppComponent]
})
export class AppModule {}
