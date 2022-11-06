/* tslint:disable */
import { NgModule, ModuleWithProviders } from '@angular/core';
import { HttpClientModule } from '@angular/common/http';
import { ApiConfiguration, ApiConfigurationInterface } from './api-configuration';

import { CaptureTimeBulkService } from './services/capture-time-bulk.service';
import { CaptureTimeService } from './services/capture-time.service';
import { CaptureViewService } from './services/capture-view.service';
import { GlobalConfigurationService } from './services/global-configuration.service';
import { TimeExporterService } from './services/time-exporter.service';

/**
 * Provider for all Api services, plus ApiConfiguration
 */
@NgModule({
  imports: [HttpClientModule],
  exports: [HttpClientModule],
  declarations: [],
  providers: [
    ApiConfiguration,
    CaptureTimeBulkService,
    CaptureTimeService,
    CaptureViewService,
    GlobalConfigurationService,
    TimeExporterService
  ]
})
export class ApiModule {
  static forRoot(customParams: ApiConfigurationInterface): ModuleWithProviders<ApiModule> {
    return {
      ngModule: ApiModule,
      providers: [
        {
          provide: ApiConfiguration,
          useValue: { rootUrl: customParams.rootUrl }
        }
      ]
    };
  }
}
