/* tslint:disable */
import { Injectable } from '@angular/core';
import { HttpClient, HttpRequest, HttpResponse, HttpHeaders } from '@angular/common/http';
import { BaseService as __BaseService } from '../base-service';
import { ApiConfiguration as __Configuration } from '../api-configuration';
import { StrictHttpResponse as __StrictHttpResponse } from '../strict-http-response';
import { Observable as __Observable } from 'rxjs';
import { map as __map, filter as __filter } from 'rxjs/operators';

import { HourglassIntegrationEditModel } from '../models/hourglass-integration-edit-model';
import { HourglassApiTestResult } from '../models/hourglass-api-test-result';
import { HourglassImportResult } from '../models/hourglass-import-result';
import { HourglassCaptureResult } from '../models/hourglass-capture-result';
@Injectable({
  providedIn: 'root',
})
class HourglassIntegrationService extends __BaseService {
  static readonly GetHourglassIntegrationSettingsPath = '/api/HourglassIntegration/GetHourglassIntegrationSettings';
  static readonly UpdateHourglassIntegrationSettingsPath = '/api/HourglassIntegration/UpdateHourglassIntegrationSettings';
  static readonly TestHourglassApiKeyPath = '/api/HourglassIntegration/TestHourglassApiKey';
  static readonly ImportHourglassProjectDataPath = '/api/HourglassIntegration/ImportHourglassProjectData';
  static readonly CaptureHourglassTimeForDayPath = '/api/HourglassIntegration/CaptureHourglassTimeForDay';

  constructor(
    config: __Configuration,
    http: HttpClient
  ) {
    super(config, http);
  }
  GetHourglassIntegrationSettingsResponse(): __Observable<__StrictHttpResponse<HourglassIntegrationEditModel>> {
    let __params = this.newParams();
    let __headers = new HttpHeaders();
    let __body: any = null;
    let req = new HttpRequest<any>(
      'GET',
      this.rootUrl + `/api/HourglassIntegration/GetHourglassIntegrationSettings`,
      __body,
      {
        headers: __headers,
        params: __params,
        responseType: 'json'
      });

    return this.http.request<any>(req).pipe(
      __filter(_r => _r instanceof HttpResponse),
      __map((_r) => {
        return _r as __StrictHttpResponse<HourglassIntegrationEditModel>;
      })
    );
  }  GetHourglassIntegrationSettings(): __Observable<HourglassIntegrationEditModel> {
    return this.GetHourglassIntegrationSettingsResponse().pipe(
      __map(_r => _r.body as HourglassIntegrationEditModel)
    );
  }

  /**
   * @param model undefined
   */
  UpdateHourglassIntegrationSettingsResponse(model: HourglassIntegrationEditModel): __Observable<__StrictHttpResponse<null>> {
    let __params = this.newParams();
    let __headers = new HttpHeaders();
    let __body: any = null;
    __body = model;
    let req = new HttpRequest<any>(
      'POST',
      this.rootUrl + `/api/HourglassIntegration/UpdateHourglassIntegrationSettings`,
      __body,
      {
        headers: __headers,
        params: __params,
        responseType: 'json'
      });

    return this.http.request<any>(req).pipe(
      __filter(_r => _r instanceof HttpResponse),
      __map((_r) => {
        return _r as __StrictHttpResponse<null>;
      })
    );
  }
  /**
   * @param model undefined
   */
  UpdateHourglassIntegrationSettings(model: HourglassIntegrationEditModel): __Observable<null> {
    return this.UpdateHourglassIntegrationSettingsResponse(model).pipe(
      __map(_r => _r.body as null)
    );
  }

  /**
   * @param model undefined
   */
  TestHourglassApiKeyResponse(model: HourglassIntegrationEditModel): __Observable<__StrictHttpResponse<HourglassApiTestResult>> {
    let __params = this.newParams();
    let __headers = new HttpHeaders();
    let __body: any = null;
    __body = model;
    let req = new HttpRequest<any>(
      'POST',
      this.rootUrl + `/api/HourglassIntegration/TestHourglassApiKey`,
      __body,
      {
        headers: __headers,
        params: __params,
        responseType: 'json'
      });

    return this.http.request<any>(req).pipe(
      __filter(_r => _r instanceof HttpResponse),
      __map((_r) => {
        return _r as __StrictHttpResponse<HourglassApiTestResult>;
      })
    );
  }
  /**
   * @param model undefined
   */
  TestHourglassApiKey(model: HourglassIntegrationEditModel): __Observable<HourglassApiTestResult> {
    return this.TestHourglassApiKeyResponse(model).pipe(
      __map(_r => _r.body as HourglassApiTestResult)
    );
  }
  ImportHourglassProjectDataResponse(): __Observable<__StrictHttpResponse<HourglassImportResult>> {
    let __params = this.newParams();
    let __headers = new HttpHeaders();
    let __body: any = null;
    let req = new HttpRequest<any>(
      'POST',
      this.rootUrl + `/api/HourglassIntegration/ImportHourglassProjectData`,
      __body,
      {
        headers: __headers,
        params: __params,
        responseType: 'json'
      });

    return this.http.request<any>(req).pipe(
      __filter(_r => _r instanceof HttpResponse),
      __map((_r) => {
        return _r as __StrictHttpResponse<HourglassImportResult>;
      })
    );
  }  ImportHourglassProjectData(): __Observable<HourglassImportResult> {
    return this.ImportHourglassProjectDataResponse().pipe(
      __map(_r => _r.body as HourglassImportResult)
    );
  }

  /**
   * @param date undefined
   */
  CaptureHourglassTimeForDayResponse(date?: string): __Observable<__StrictHttpResponse<HourglassCaptureResult>> {
    let __params = this.newParams();
    let __headers = new HttpHeaders();
    let __body: any = null;
    if (date != null) __params = __params.set('date', date.toString());
    let req = new HttpRequest<any>(
      'POST',
      this.rootUrl + `/api/HourglassIntegration/CaptureHourglassTimeForDay`,
      __body,
      {
        headers: __headers,
        params: __params,
        responseType: 'json'
      });

    return this.http.request<any>(req).pipe(
      __filter(_r => _r instanceof HttpResponse),
      __map((_r) => {
        return _r as __StrictHttpResponse<HourglassCaptureResult>;
      })
    );
  }
  /**
   * @param date undefined
   */
  CaptureHourglassTimeForDay(date?: string): __Observable<HourglassCaptureResult> {
    return this.CaptureHourglassTimeForDayResponse(date).pipe(
      __map(_r => _r.body as HourglassCaptureResult)
    );
  }
}

module HourglassIntegrationService {
}

export { HourglassIntegrationService }
