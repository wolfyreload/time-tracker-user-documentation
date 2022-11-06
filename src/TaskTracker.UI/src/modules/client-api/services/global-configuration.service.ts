/* tslint:disable */
import { Injectable } from '@angular/core';
import { HttpClient, HttpRequest, HttpResponse, HttpHeaders } from '@angular/common/http';
import { BaseService as __BaseService } from '../base-service';
import { ApiConfiguration as __Configuration } from '../api-configuration';
import { StrictHttpResponse as __StrictHttpResponse } from '../strict-http-response';
import { Observable as __Observable } from 'rxjs';
import { map as __map, filter as __filter } from 'rxjs/operators';

import { GlobalConfigurationEditModel } from '../models/global-configuration-edit-model';
@Injectable({
  providedIn: 'root'
})
class GlobalConfigurationService extends __BaseService {
  static readonly GetGlobalConfigurationSettingsPath =
    '/api/GlobalConfiguration/GetGlobalConfigurationSettings';
  static readonly UpdateGlobalConfigurationSettingsPath =
    '/api/GlobalConfiguration/UpdateGlobalConfigurationSettings';

  constructor(config: __Configuration, http: HttpClient) {
    super(config, http);
  }
  GetGlobalConfigurationSettingsResponse(): __Observable<
    __StrictHttpResponse<GlobalConfigurationEditModel>
  > {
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
      }
    );

    return this.http.request<any>(req).pipe(
      __filter((_r) => _r instanceof HttpResponse),
      __map((_r) => {
        return _r as __StrictHttpResponse<GlobalConfigurationEditModel>;
      })
    );
  }
  GetGlobalConfigurationSettings(): __Observable<GlobalConfigurationEditModel> {
    return this.GetGlobalConfigurationSettingsResponse().pipe(
      __map((_r) => _r.body as GlobalConfigurationEditModel)
    );
  }

  /**
   * @param model undefined
   */
  UpdateGlobalConfigurationSettingsResponse(
    model: GlobalConfigurationEditModel
  ): __Observable<__StrictHttpResponse<null>> {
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
      }
    );

    return this.http.request<any>(req).pipe(
      __filter((_r) => _r instanceof HttpResponse),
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
      __map((_r) => _r.body as null)
    );
  }
}

module GlobalConfigurationService {}

export { GlobalConfigurationService };
