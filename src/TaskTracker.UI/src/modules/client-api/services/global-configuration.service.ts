/* tslint:disable */
import { Injectable } from '@angular/core';
import { HttpClient, HttpRequest, HttpResponse, HttpHeaders } from '@angular/common/http';
import { BaseService as __BaseService } from '../base-service';
import { ApiConfiguration as __Configuration } from '../api-configuration';
import { StrictHttpResponse as __StrictHttpResponse } from '../strict-http-response';
import { Observable as __Observable } from 'rxjs';
import { map as __map, filter as __filter } from 'rxjs/operators';

import { GlobalConfigurationEditModel } from '../models/global-configuration-edit-model';
import { RetentionSettingsEditModel } from '../models/retention-settings-edit-model';
@Injectable({
  providedIn: 'root',
})
class GlobalConfigurationService extends __BaseService {
  static readonly GetGlobalConfigurationSettingsPath = '/api/GlobalConfiguration/GetGlobalConfigurationSettings';
  static readonly UpdateGlobalConfigurationSettingsPath = '/api/GlobalConfiguration/UpdateGlobalConfigurationSettings';
  static readonly GetRetentionSettingsPath = '/api/GlobalConfiguration/GetRetentionSettings';
  static readonly UpdateRetentionSettingsPath = '/api/GlobalConfiguration/UpdateRetentionSettings';

  constructor(
    config: __Configuration,
    http: HttpClient
  ) {
    super(config, http);
  }
  GetGlobalConfigurationSettingsResponse(): __Observable<__StrictHttpResponse<GlobalConfigurationEditModel>> {
    let __params = this.newParams();
    let __headers = new HttpHeaders();
    let __body: any = null;
    let req = new HttpRequest<any>(
      'GET',
      this.rootUrl + `/api/GlobalConfiguration/GetGlobalConfigurationSettings`,
      __body,
      {
        headers: __headers,
        params: __params,
        responseType: 'json'
      });

    return this.http.request<any>(req).pipe(
      __filter(_r => _r instanceof HttpResponse),
      __map((_r) => {
        return _r as __StrictHttpResponse<GlobalConfigurationEditModel>;
      })
    );
  }  GetGlobalConfigurationSettings(): __Observable<GlobalConfigurationEditModel> {
    return this.GetGlobalConfigurationSettingsResponse().pipe(
      __map(_r => _r.body as GlobalConfigurationEditModel)
    );
  }

  /**
   * @param model undefined
   */
  UpdateGlobalConfigurationSettingsResponse(model: GlobalConfigurationEditModel): __Observable<__StrictHttpResponse<null>> {
    let __params = this.newParams();
    let __headers = new HttpHeaders();
    let __body: any = null;
    __body = model;
    let req = new HttpRequest<any>(
      'POST',
      this.rootUrl + `/api/GlobalConfiguration/UpdateGlobalConfigurationSettings`,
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
  UpdateGlobalConfigurationSettings(model: GlobalConfigurationEditModel): __Observable<null> {
    return this.UpdateGlobalConfigurationSettingsResponse(model).pipe(
      __map(_r => _r.body as null)
    );
  }
  GetRetentionSettingsResponse(): __Observable<__StrictHttpResponse<RetentionSettingsEditModel>> {
    let __params = this.newParams();
    let __headers = new HttpHeaders();
    let __body: any = null;
    let req = new HttpRequest<any>(
      'GET',
      this.rootUrl + `/api/GlobalConfiguration/GetRetentionSettings`,
      __body,
      {
        headers: __headers,
        params: __params,
        responseType: 'json'
      });

    return this.http.request<any>(req).pipe(
      __filter(_r => _r instanceof HttpResponse),
      __map((_r) => {
        return _r as __StrictHttpResponse<RetentionSettingsEditModel>;
      })
    );
  }  GetRetentionSettings(): __Observable<RetentionSettingsEditModel> {
    return this.GetRetentionSettingsResponse().pipe(
      __map(_r => _r.body as RetentionSettingsEditModel)
    );
  }

  /**
   * @param model undefined
   */
  UpdateRetentionSettingsResponse(model: RetentionSettingsEditModel): __Observable<__StrictHttpResponse<null>> {
    let __params = this.newParams();
    let __headers = new HttpHeaders();
    let __body: any = null;
    __body = model;
    let req = new HttpRequest<any>(
      'POST',
      this.rootUrl + `/api/GlobalConfiguration/UpdateRetentionSettings`,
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
  UpdateRetentionSettings(model: RetentionSettingsEditModel): __Observable<null> {
    return this.UpdateRetentionSettingsResponse(model).pipe(
      __map(_r => _r.body as null)
    );
  }
}

module GlobalConfigurationService {
}

export { GlobalConfigurationService }
