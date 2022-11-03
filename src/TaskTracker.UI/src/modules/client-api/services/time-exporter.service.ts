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

import { TimeExporterItemModel } from '../models/time-exporter-item-model';

@Injectable({
  providedIn: 'root'
})
export class TimeExporterService extends BaseService {
  constructor(config: ApiConfiguration, http: HttpClient) {
    super(config, http);
  }

  /**
   * Path part for operation apiTimeExporterGetTimeExportItemGet
   */
  static readonly ApiTimeExporterGetTimeExportItemGetPath = '/api/TimeExporter/GetTimeExportItem';

  /**
   * This method provides access to the full `HttpResponse`, allowing access to response headers.
   * To access only the response body, use `apiTimeExporterGetTimeExportItemGet$Plain()` instead.
   *
   * This method doesn't expect any request body.
   */
  apiTimeExporterGetTimeExportItemGet$Plain$Response(params?: {
    date?: string;
    context?: HttpContext;
  }): Observable<StrictHttpResponse<TimeExporterItemModel>> {
    const rb = new RequestBuilder(
      this.rootUrl,
      TimeExporterService.ApiTimeExporterGetTimeExportItemGetPath,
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
          return r as StrictHttpResponse<TimeExporterItemModel>;
        })
      );
  }

  /**
   * This method provides access to only to the response body.
   * To access the full response (for headers, for example), `apiTimeExporterGetTimeExportItemGet$Plain$Response()` instead.
   *
   * This method doesn't expect any request body.
   */
  apiTimeExporterGetTimeExportItemGet$Plain(params?: {
    date?: string;
    context?: HttpContext;
  }): Observable<TimeExporterItemModel> {
    return this.apiTimeExporterGetTimeExportItemGet$Plain$Response(params).pipe(
      map((r: StrictHttpResponse<TimeExporterItemModel>) => r.body as TimeExporterItemModel)
    );
  }

  /**
   * This method provides access to the full `HttpResponse`, allowing access to response headers.
   * To access only the response body, use `apiTimeExporterGetTimeExportItemGet$Json()` instead.
   *
   * This method doesn't expect any request body.
   */
  apiTimeExporterGetTimeExportItemGet$Json$Response(params?: {
    date?: string;
    context?: HttpContext;
  }): Observable<StrictHttpResponse<TimeExporterItemModel>> {
    const rb = new RequestBuilder(
      this.rootUrl,
      TimeExporterService.ApiTimeExporterGetTimeExportItemGetPath,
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
          return r as StrictHttpResponse<TimeExporterItemModel>;
        })
      );
  }

  /**
   * This method provides access to only to the response body.
   * To access the full response (for headers, for example), `apiTimeExporterGetTimeExportItemGet$Json$Response()` instead.
   *
   * This method doesn't expect any request body.
   */
  apiTimeExporterGetTimeExportItemGet$Json(params?: {
    date?: string;
    context?: HttpContext;
  }): Observable<TimeExporterItemModel> {
    return this.apiTimeExporterGetTimeExportItemGet$Json$Response(params).pipe(
      map((r: StrictHttpResponse<TimeExporterItemModel>) => r.body as TimeExporterItemModel)
    );
  }
}
