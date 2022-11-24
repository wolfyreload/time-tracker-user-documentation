/* tslint:disable */
import { Injectable } from '@angular/core';
import { HttpClient, HttpRequest, HttpResponse, HttpHeaders } from '@angular/common/http';
import { BaseService as __BaseService } from '../base-service';
import { ApiConfiguration as __Configuration } from '../api-configuration';
import { StrictHttpResponse as __StrictHttpResponse } from '../strict-http-response';
import { Observable as __Observable } from 'rxjs';
import { map as __map, filter as __filter } from 'rxjs/operators';

import { CaptureViewListModel } from '../models/capture-view-list-model';
import { ScreenshotModel } from '../models/screenshot-model';
@Injectable({
  providedIn: 'root'
})
class CaptureViewService extends __BaseService {
  static readonly GetCaptureListPath = '/api/CaptureView/GetCaptureList';
  static readonly GetScreenshotPath = '/api/CaptureView/GetScreenshot/{timeCaptureID}';
  static readonly DeleteScreenshotPath = '/api/CaptureView/DeleteScreenshot/{timeCaptureID}';

  constructor(config: __Configuration, http: HttpClient) {
    super(config, http);
  }

  /**
   * @param date undefined
   */
  GetCaptureListResponse(
    date?: null | string
  ): __Observable<__StrictHttpResponse<Array<CaptureViewListModel>>> {
    let __params = this.newParams();
    let __headers = new HttpHeaders();
    let __body: any = null;
    if (date != null) __params = __params.set('date', date.toString());
    let req = new HttpRequest<any>(
      'GET',
      this.rootUrl + `/api/CaptureView/GetCaptureList`,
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
        return _r as __StrictHttpResponse<Array<CaptureViewListModel>>;
      })
    );
  }
  /**
   * @param date undefined
   */
  GetCaptureList(date?: null | string): __Observable<Array<CaptureViewListModel>> {
    return this.GetCaptureListResponse(date).pipe(
      __map((_r) => _r.body as Array<CaptureViewListModel>)
    );
  }

  /**
   * @param timeCaptureID undefined
   */
  GetScreenshotResponse(
    timeCaptureID: number
  ): __Observable<__StrictHttpResponse<ScreenshotModel>> {
    let __params = this.newParams();
    let __headers = new HttpHeaders();
    let __body: any = null;

    let req = new HttpRequest<any>(
      'GET',
      this.rootUrl + `/api/CaptureView/GetScreenshot/${encodeURIComponent(String(timeCaptureID))}`,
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
        return _r as __StrictHttpResponse<ScreenshotModel>;
      })
    );
  }
  /**
   * @param timeCaptureID undefined
   */
  GetScreenshot(timeCaptureID: number): __Observable<ScreenshotModel> {
    return this.GetScreenshotResponse(timeCaptureID).pipe(
      __map((_r) => _r.body as ScreenshotModel)
    );
  }

  /**
   * @param timeCaptureID undefined
   */
  DeleteScreenshotResponse(timeCaptureID: number): __Observable<__StrictHttpResponse<null>> {
    let __params = this.newParams();
    let __headers = new HttpHeaders();
    let __body: any = null;

    let req = new HttpRequest<any>(
      'DELETE',
      this.rootUrl +
        `/api/CaptureView/DeleteScreenshot/${encodeURIComponent(String(timeCaptureID))}`,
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
   * @param timeCaptureID undefined
   */
  DeleteScreenshot(timeCaptureID: number): __Observable<null> {
    return this.DeleteScreenshotResponse(timeCaptureID).pipe(__map((_r) => _r.body as null));
  }
}

module CaptureViewService {}

export { CaptureViewService };
