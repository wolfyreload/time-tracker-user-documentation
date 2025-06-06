/* tslint:disable */
import { NgModule, ModuleWithProviders } from '@angular/core';
import { HttpClientModule } from '@angular/common/http';
import { ApiConfiguration, ApiConfigurationInterface } from './api-configuration';

import { AutoCaptureService } from './services/auto-capture.service';
import { CaptureTimeBulkService } from './services/capture-time-bulk.service';
import { CaptureTimeService } from './services/capture-time.service';
import { CaptureViewService } from './services/capture-view.service';
import { ExclusionService } from './services/exclusion.service';
import { GlobalConfigurationService } from './services/global-configuration.service';
import { HourglassIntegrationService } from './services/hourglass-integration.service';
import { RetentionSettingsService } from './services/retention-settings.service';
import { TimeSummaryService } from './services/time-summary.service';
import { VersionService } from './services/version.service';

/**
 * Provider for all Api services, plus ApiConfiguration
 */
@NgModule({
  imports: [HttpClientModule],
  exports: [HttpClientModule],
  declarations: [],
  providers: [
    ApiConfiguration,
    AutoCaptureService,
    CaptureTimeBulkService,
    CaptureTimeService,
    CaptureViewService,
    ExclusionService,
    GlobalConfigurationService,
    HourglassIntegrationService,
    RetentionSettingsService,
    TimeSummaryService,
    VersionService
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
