/* tslint:disable */
import { Injectable } from '@angular/core';
import { HttpClient, HttpRequest, HttpResponse, HttpHeaders } from '@angular/common/http';
import { BaseService as __BaseService } from '../base-service';
import { ApiConfiguration as __Configuration } from '../api-configuration';
import { StrictHttpResponse as __StrictHttpResponse } from '../strict-http-response';
import { Observable as __Observable } from 'rxjs';
import { map as __map, filter as __filter } from 'rxjs/operators';

import { TimeCaptureBulkUpdateModel } from '../models/time-capture-bulk-update-model';
import { TimeCaptureBulkDeleteModel } from '../models/time-capture-bulk-delete-model';
@Injectable({
  providedIn: 'root',
})
class CaptureTimeBulkService extends __BaseService {
  static readonly BulkUpdateTimeCapturePath = '/api/CaptureTimeBulk/BulkUpdateTimeCapture';
  static readonly BulkDeleteTimeCapturePath = '/api/CaptureTimeBulk/BulkDeleteTimeCapture';

  constructor(
    config: __Configuration,
    http: HttpClient
  ) {
    super(config, http);
  }

  /**
   * @param model undefined
   */
  BulkUpdateTimeCaptureResponse(model: TimeCaptureBulkUpdateModel): __Observable<__StrictHttpResponse<null>> {
    let __params = this.newParams();
    let __headers = new HttpHeaders();
    let __body: any = null;
    __body = model;
    let req = new HttpRequest<any>(
      'POST',
      this.rootUrl + `/api/CaptureTimeBulk/BulkUpdateTimeCapture`,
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
  BulkUpdateTimeCapture(model: TimeCaptureBulkUpdateModel): __Observable<null> {
    return this.BulkUpdateTimeCaptureResponse(model).pipe(
      __map(_r => _r.body as null)
    );
  }

  /**
   * @param model undefined
   */
  BulkDeleteTimeCaptureResponse(model: TimeCaptureBulkDeleteModel): __Observable<__StrictHttpResponse<null>> {
    let __params = this.newParams();
    let __headers = new HttpHeaders();
    let __body: any = null;
    __body = model;
    let req = new HttpRequest<any>(
      'DELETE',
      this.rootUrl + `/api/CaptureTimeBulk/BulkDeleteTimeCapture`,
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
  BulkDeleteTimeCapture(model: TimeCaptureBulkDeleteModel): __Observable<null> {
    return this.BulkDeleteTimeCaptureResponse(model).pipe(
      __map(_r => _r.body as null)
    );
  }
}

module CaptureTimeBulkService {
}

export { CaptureTimeBulkService }
