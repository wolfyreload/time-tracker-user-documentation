/* tslint:disable */
import { Injectable } from '@angular/core';
import { HttpClient, HttpRequest, HttpResponse, HttpHeaders } from '@angular/common/http';
import { BaseService as __BaseService } from '../base-service';
import { ApiConfiguration as __Configuration } from '../api-configuration';
import { StrictHttpResponse as __StrictHttpResponse } from '../strict-http-response';
import { Observable as __Observable } from 'rxjs';
import { map as __map, filter as __filter } from 'rxjs/operators';

import { ExclusionListModel } from '../models/exclusion-list-model';
import { ExclusionEditModel } from '../models/exclusion-edit-model';
@Injectable({
  providedIn: 'root',
})
class ExclusionService extends __BaseService {
  static readonly GetExclusionListPath = '/api/Exclusion/GetExclusionList';
  static readonly UpdateExclusionPath = '/api/Exclusion/UpdateExclusion';
  static readonly DeleteExclusionPath = '/api/Exclusion/DeleteExclusion';

  constructor(
    config: __Configuration,
    http: HttpClient
  ) {
    super(config, http);
  }
  GetExclusionListResponse(): __Observable<__StrictHttpResponse<Array<ExclusionListModel>>> {
    let __params = this.newParams();
    let __headers = new HttpHeaders();
    let __body: any = null;
    let req = new HttpRequest<any>(
      'GET',
      this.rootUrl + `/api/Exclusion/GetExclusionList`,
      __body,
      {
        headers: __headers,
        params: __params,
        responseType: 'json'
      });

    return this.http.request<any>(req).pipe(
      __filter(_r => _r instanceof HttpResponse),
      __map((_r) => {
        return _r as __StrictHttpResponse<Array<ExclusionListModel>>;
      })
    );
  }  GetExclusionList(): __Observable<Array<ExclusionListModel>> {
    return this.GetExclusionListResponse().pipe(
      __map(_r => _r.body as Array<ExclusionListModel>)
    );
  }

  /**
   * @param model undefined
   */
  UpdateExclusionResponse(model: ExclusionEditModel): __Observable<__StrictHttpResponse<null>> {
    let __params = this.newParams();
    let __headers = new HttpHeaders();
    let __body: any = null;
    __body = model;
    let req = new HttpRequest<any>(
      'POST',
      this.rootUrl + `/api/Exclusion/UpdateExclusion`,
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
  UpdateExclusion(model: ExclusionEditModel): __Observable<null> {
    return this.UpdateExclusionResponse(model).pipe(
      __map(_r => _r.body as null)
    );
  }

  /**
   * @param exclusionID undefined
   */
  DeleteExclusionResponse(exclusionID?: number): __Observable<__StrictHttpResponse<null>> {
    let __params = this.newParams();
    let __headers = new HttpHeaders();
    let __body: any = null;
    if (exclusionID != null) __params = __params.set('exclusionID', exclusionID.toString());
    let req = new HttpRequest<any>(
      'DELETE',
      this.rootUrl + `/api/Exclusion/DeleteExclusion`,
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
   * @param exclusionID undefined
   */
  DeleteExclusion(exclusionID?: number): __Observable<null> {
    return this.DeleteExclusionResponse(exclusionID).pipe(
      __map(_r => _r.body as null)
    );
  }
}

module ExclusionService {
}

export { ExclusionService }
