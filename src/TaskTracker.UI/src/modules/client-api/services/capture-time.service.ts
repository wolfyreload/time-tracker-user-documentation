/* tslint:disable */
import { Injectable } from '@angular/core';
import { HttpClient, HttpRequest, HttpResponse, HttpHeaders } from '@angular/common/http';
import { BaseService as __BaseService } from '../base-service';
import { ApiConfiguration as __Configuration } from '../api-configuration';
import { StrictHttpResponse as __StrictHttpResponse } from '../strict-http-response';
import { Observable as __Observable } from 'rxjs';
import { map as __map, filter as __filter } from 'rxjs/operators';

import { ProjectInformationList } from '../models/project-information-list';
import { TimeCaptureEditModel } from '../models/time-capture-edit-model';
@Injectable({
  providedIn: 'root'
})
class CaptureTimeService extends __BaseService {
  static readonly GetProjectInformationListPath = '/api/CaptureTime/GetProjectInformationList';
  static readonly UpdateTimeCapturePath = '/api/CaptureTime/UpdateTimeCapture';

  constructor(config: __Configuration, http: HttpClient) {
    super(config, http);
  }
  GetProjectInformationListResponse(): __Observable<
    __StrictHttpResponse<Array<ProjectInformationList>>
  > {
    let __params = this.newParams();
    let __headers = new HttpHeaders();
    let __body: any = null;
    let req = new HttpRequest<any>(
      'GET',
      this.rootUrl + `/api/CaptureTime/GetProjectInformationList`,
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
        return _r as __StrictHttpResponse<Array<ProjectInformationList>>;
      })
    );
  }
  GetProjectInformationList(): __Observable<Array<ProjectInformationList>> {
    return this.GetProjectInformationListResponse().pipe(
      __map((_r) => _r.body as Array<ProjectInformationList>)
    );
  }

  /**
   * @param model undefined
   */
  UpdateTimeCaptureResponse(model: TimeCaptureEditModel): __Observable<__StrictHttpResponse<null>> {
    let __params = this.newParams();
    let __headers = new HttpHeaders();
    let __body: any = null;
    __body = model;
    let req = new HttpRequest<any>(
      'POST',
      this.rootUrl + `/api/CaptureTime/UpdateTimeCapture`,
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
  UpdateTimeCapture(model: TimeCaptureEditModel): __Observable<null> {
    return this.UpdateTimeCaptureResponse(model).pipe(__map((_r) => _r.body as null));
  }
}

module CaptureTimeService {}

export { CaptureTimeService };
