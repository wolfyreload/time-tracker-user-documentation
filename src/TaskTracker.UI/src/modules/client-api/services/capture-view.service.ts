/* tslint:disable */
/* eslint-disable */
import { Injectable } from '@angular/core';
import { HttpClient, HttpResponse, HttpContext } from '@angular/common/http';
import { BaseService } from '../base-service';
import { ApiConfiguration } from '../api-configuration';
import { StrictHttpResponse } from '../strict-http-response';
import { RequestBuilder } from '../request-builder';
import { Observable } from 'rxjs';
import { map, filter } from 'rxjs/operators';

import { CaptureViewListModel } from '../models/capture-view-list-model';
import { ScreenshotModel } from '../models/screenshot-model';

@Injectable({
  providedIn: 'root'
})
export class CaptureViewService extends BaseService {
  constructor(config: ApiConfiguration, http: HttpClient) {
    super(config, http);
  }

  /**
   * Path part for operation apiCaptureViewGetCaptureListGet
   */
  static readonly ApiCaptureViewGetCaptureListGetPath = '/api/CaptureView/GetCaptureList';

  /**
   * This method provides access to the full `HttpResponse`, allowing access to response headers.
   * To access only the response body, use `apiCaptureViewGetCaptureListGet$Plain()` instead.
   *
   * This method doesn't expect any request body.
   */
  apiCaptureViewGetCaptureListGet$Plain$Response(params?: {
    date?: string;
    context?: HttpContext;
  }): Observable<StrictHttpResponse<Array<CaptureViewListModel>>> {
    const rb = new RequestBuilder(
      this.rootUrl,
      CaptureViewService.ApiCaptureViewGetCaptureListGetPath,
      'get'
    );
    if (params) {
      rb.query('date', params.date, {});
    }

    return this.http
      .request(
        rb.build({
          responseType: 'text',
          accept: 'text/plain',
          context: params?.context
        })
      )
      .pipe(
        filter((r: any) => r instanceof HttpResponse),
        map((r: HttpResponse<any>) => {
          return r as StrictHttpResponse<Array<CaptureViewListModel>>;
        })
      );
  }

  /**
   * This method provides access to only to the response body.
   * To access the full response (for headers, for example), `apiCaptureViewGetCaptureListGet$Plain$Response()` instead.
   *
   * This method doesn't expect any request body.
   */
  apiCaptureViewGetCaptureListGet$Plain(params?: {
    date?: string;
    context?: HttpContext;
  }): Observable<Array<CaptureViewListModel>> {
    return this.apiCaptureViewGetCaptureListGet$Plain$Response(params).pipe(
      map(
        (r: StrictHttpResponse<Array<CaptureViewListModel>>) =>
          r.body as Array<CaptureViewListModel>
      )
    );
  }

  /**
   * This method provides access to the full `HttpResponse`, allowing access to response headers.
   * To access only the response body, use `apiCaptureViewGetCaptureListGet$Json()` instead.
   *
   * This method doesn't expect any request body.
   */
  apiCaptureViewGetCaptureListGet$Json$Response(params?: {
    date?: string;
    context?: HttpContext;
  }): Observable<StrictHttpResponse<Array<CaptureViewListModel>>> {
    const rb = new RequestBuilder(
      this.rootUrl,
      CaptureViewService.ApiCaptureViewGetCaptureListGetPath,
      'get'
    );
    if (params) {
      rb.query('date', params.date, {});
    }

    return this.http
      .request(
        rb.build({
          responseType: 'json',
          accept: 'text/json',
          context: params?.context
        })
      )
      .pipe(
        filter((r: any) => r instanceof HttpResponse),
        map((r: HttpResponse<any>) => {
          return r as StrictHttpResponse<Array<CaptureViewListModel>>;
        })
      );
  }

  /**
   * This method provides access to only to the response body.
   * To access the full response (for headers, for example), `apiCaptureViewGetCaptureListGet$Json$Response()` instead.
   *
   * This method doesn't expect any request body.
   */
  apiCaptureViewGetCaptureListGet$Json(params?: {
    date?: string;
    context?: HttpContext;
  }): Observable<Array<CaptureViewListModel>> {
    return this.apiCaptureViewGetCaptureListGet$Json$Response(params).pipe(
      map(
        (r: StrictHttpResponse<Array<CaptureViewListModel>>) =>
          r.body as Array<CaptureViewListModel>
      )
    );
  }

  /**
   * Path part for operation apiCaptureViewGetScreenshotTimeCaptureIdGet
   */
  static readonly ApiCaptureViewGetScreenshotTimeCaptureIdGetPath =
    '/api/CaptureView/GetScreenshot/{timeCaptureID}';

  /**
   * This method provides access to the full `HttpResponse`, allowing access to response headers.
   * To access only the response body, use `apiCaptureViewGetScreenshotTimeCaptureIdGet$Plain()` instead.
   *
   * This method doesn't expect any request body.
   */
  apiCaptureViewGetScreenshotTimeCaptureIdGet$Plain$Response(params: {
    timeCaptureID: number;
    context?: HttpContext;
  }): Observable<StrictHttpResponse<ScreenshotModel>> {
    const rb = new RequestBuilder(
      this.rootUrl,
      CaptureViewService.ApiCaptureViewGetScreenshotTimeCaptureIdGetPath,
      'get'
    );
    if (params) {
      rb.path('timeCaptureID', params.timeCaptureID, {});
    }

    return this.http
      .request(
        rb.build({
          responseType: 'text',
          accept: 'text/plain',
          context: params?.context
        })
      )
      .pipe(
        filter((r: any) => r instanceof HttpResponse),
        map((r: HttpResponse<any>) => {
          return r as StrictHttpResponse<ScreenshotModel>;
        })
      );
  }

  /**
   * This method provides access to only to the response body.
   * To access the full response (for headers, for example), `apiCaptureViewGetScreenshotTimeCaptureIdGet$Plain$Response()` instead.
   *
   * This method doesn't expect any request body.
   */
  apiCaptureViewGetScreenshotTimeCaptureIdGet$Plain(params: {
    timeCaptureID: number;
    context?: HttpContext;
  }): Observable<ScreenshotModel> {
    return this.apiCaptureViewGetScreenshotTimeCaptureIdGet$Plain$Response(params).pipe(
      map((r: StrictHttpResponse<ScreenshotModel>) => r.body as ScreenshotModel)
    );
  }

  /**
   * This method provides access to the full `HttpResponse`, allowing access to response headers.
   * To access only the response body, use `apiCaptureViewGetScreenshotTimeCaptureIdGet$Json()` instead.
   *
   * This method doesn't expect any request body.
   */
  apiCaptureViewGetScreenshotTimeCaptureIdGet$Json$Response(params: {
    timeCaptureID: number;
    context?: HttpContext;
  }): Observable<StrictHttpResponse<ScreenshotModel>> {
    const rb = new RequestBuilder(
      this.rootUrl,
      CaptureViewService.ApiCaptureViewGetScreenshotTimeCaptureIdGetPath,
      'get'
    );
    if (params) {
      rb.path('timeCaptureID', params.timeCaptureID, {});
    }

    return this.http
      .request(
        rb.build({
          responseType: 'json',
          accept: 'text/json',
          context: params?.context
        })
      )
      .pipe(
        filter((r: any) => r instanceof HttpResponse),
        map((r: HttpResponse<any>) => {
          return r as StrictHttpResponse<ScreenshotModel>;
        })
      );
  }

  /**
   * This method provides access to only to the response body.
   * To access the full response (for headers, for example), `apiCaptureViewGetScreenshotTimeCaptureIdGet$Json$Response()` instead.
   *
   * This method doesn't expect any request body.
   */
  apiCaptureViewGetScreenshotTimeCaptureIdGet$Json(params: {
    timeCaptureID: number;
    context?: HttpContext;
  }): Observable<ScreenshotModel> {
    return this.apiCaptureViewGetScreenshotTimeCaptureIdGet$Json$Response(params).pipe(
      map((r: StrictHttpResponse<ScreenshotModel>) => r.body as ScreenshotModel)
    );
  }
}
