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

import { TimeExporterListModel } from '../models/time-exporter-list-model';

@Injectable({
  providedIn: 'root'
})
export class TimeExporterService extends BaseService {
  constructor(config: ApiConfiguration, http: HttpClient) {
    super(config, http);
  }

  /**
   * Path part for operation apiTimeExporterGetTimeExportListGet
   */
  static readonly ApiTimeExporterGetTimeExportListGetPath = '/api/TimeExporter/GetTimeExportList';

  /**
   * This method provides access to the full `HttpResponse`, allowing access to response headers.
   * To access only the response body, use `apiTimeExporterGetTimeExportListGet$Plain()` instead.
   *
   * This method doesn't expect any request body.
   */
  apiTimeExporterGetTimeExportListGet$Plain$Response(params?: {
    date?: string;
    context?: HttpContext;
  }): Observable<StrictHttpResponse<Array<TimeExporterListModel>>> {
    const rb = new RequestBuilder(
      this.rootUrl,
      TimeExporterService.ApiTimeExporterGetTimeExportListGetPath,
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
          return r as StrictHttpResponse<Array<TimeExporterListModel>>;
        })
      );
  }

  /**
   * This method provides access to only to the response body.
   * To access the full response (for headers, for example), `apiTimeExporterGetTimeExportListGet$Plain$Response()` instead.
   *
   * This method doesn't expect any request body.
   */
  apiTimeExporterGetTimeExportListGet$Plain(params?: {
    date?: string;
    context?: HttpContext;
  }): Observable<Array<TimeExporterListModel>> {
    return this.apiTimeExporterGetTimeExportListGet$Plain$Response(params).pipe(
      map(
        (r: StrictHttpResponse<Array<TimeExporterListModel>>) =>
          r.body as Array<TimeExporterListModel>
      )
    );
  }

  /**
   * This method provides access to the full `HttpResponse`, allowing access to response headers.
   * To access only the response body, use `apiTimeExporterGetTimeExportListGet$Json()` instead.
   *
   * This method doesn't expect any request body.
   */
  apiTimeExporterGetTimeExportListGet$Json$Response(params?: {
    date?: string;
    context?: HttpContext;
  }): Observable<StrictHttpResponse<Array<TimeExporterListModel>>> {
    const rb = new RequestBuilder(
      this.rootUrl,
      TimeExporterService.ApiTimeExporterGetTimeExportListGetPath,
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
          return r as StrictHttpResponse<Array<TimeExporterListModel>>;
        })
      );
  }

  /**
   * This method provides access to only to the response body.
   * To access the full response (for headers, for example), `apiTimeExporterGetTimeExportListGet$Json$Response()` instead.
   *
   * This method doesn't expect any request body.
   */
  apiTimeExporterGetTimeExportListGet$Json(params?: {
    date?: string;
    context?: HttpContext;
  }): Observable<Array<TimeExporterListModel>> {
    return this.apiTimeExporterGetTimeExportListGet$Json$Response(params).pipe(
      map(
        (r: StrictHttpResponse<Array<TimeExporterListModel>>) =>
          r.body as Array<TimeExporterListModel>
      )
    );
  }
}
