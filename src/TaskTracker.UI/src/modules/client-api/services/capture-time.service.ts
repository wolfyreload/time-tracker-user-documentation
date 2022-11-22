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
  static readonly GetTicketLookupListPath = '/api/CaptureTime/GetTicketLookupList';
  static readonly GetLastDescripitonPath = '/api/CaptureTime/GetLastDescripiton';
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
   * @param params The `CaptureTimeService.GetTicketLookupListParams` containing the following parameters:
   *
   * - `projectName`:
   *
   * - `clientName`:
   *
   * - `activityName`:
   */
  GetTicketLookupListResponse(
    params: CaptureTimeService.GetTicketLookupListParams
  ): __Observable<__StrictHttpResponse<Array<string>>> {
    let __params = this.newParams();
    let __headers = new HttpHeaders();
    let __body: any = null;
    if (params.projectName != null)
      __params = __params.set('projectName', params.projectName.toString());
    if (params.clientName != null)
      __params = __params.set('clientName', params.clientName.toString());
    if (params.activityName != null)
      __params = __params.set('activityName', params.activityName.toString());
    let req = new HttpRequest<any>(
      'GET',
      this.rootUrl + `/api/CaptureTime/GetTicketLookupList`,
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
        return _r as __StrictHttpResponse<Array<string>>;
      })
    );
  }
  /**
   * @param params The `CaptureTimeService.GetTicketLookupListParams` containing the following parameters:
   *
   * - `projectName`:
   *
   * - `clientName`:
   *
   * - `activityName`:
   */
  GetTicketLookupList(
    params: CaptureTimeService.GetTicketLookupListParams
  ): __Observable<Array<string>> {
    return this.GetTicketLookupListResponse(params).pipe(__map((_r) => _r.body as Array<string>));
  }

  /**
   * @param params The `CaptureTimeService.GetLastDescripitonParams` containing the following parameters:
   *
   * - `ticketNumber`:
   *
   * - `projectName`:
   *
   * - `clientName`:
   *
   * - `activityName`:
   */
  GetLastDescripitonResponse(
    params: CaptureTimeService.GetLastDescripitonParams
  ): __Observable<__StrictHttpResponse<string>> {
    let __params = this.newParams();
    let __headers = new HttpHeaders();
    let __body: any = null;
    if (params.ticketNumber != null)
      __params = __params.set('ticketNumber', params.ticketNumber.toString());
    if (params.projectName != null)
      __params = __params.set('projectName', params.projectName.toString());
    if (params.clientName != null)
      __params = __params.set('clientName', params.clientName.toString());
    if (params.activityName != null)
      __params = __params.set('activityName', params.activityName.toString());
    let req = new HttpRequest<any>(
      'GET',
      this.rootUrl + `/api/CaptureTime/GetLastDescripiton`,
      __body,
      {
        headers: __headers,
        params: __params,
        responseType: 'text'
      }
    );

    return this.http.request<any>(req).pipe(
      __filter((_r) => _r instanceof HttpResponse),
      __map((_r) => {
        return _r as __StrictHttpResponse<string>;
      })
    );
  }
  /**
   * @param params The `CaptureTimeService.GetLastDescripitonParams` containing the following parameters:
   *
   * - `ticketNumber`:
   *
   * - `projectName`:
   *
   * - `clientName`:
   *
   * - `activityName`:
   */
  GetLastDescripiton(params: CaptureTimeService.GetLastDescripitonParams): __Observable<string> {
    return this.GetLastDescripitonResponse(params).pipe(__map((_r) => _r.body as string));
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

module CaptureTimeService {
  /**
   * Parameters for GetTicketLookupList
   */
  export interface GetTicketLookupListParams {
    projectName?: null | string;
    clientName?: null | string;
    activityName?: null | string;
  }

  /**
   * Parameters for GetLastDescripiton
   */
  export interface GetLastDescripitonParams {
    ticketNumber?: null | string;
    projectName?: null | string;
    clientName?: null | string;
    activityName?: null | string;
  }
}

export { CaptureTimeService };
