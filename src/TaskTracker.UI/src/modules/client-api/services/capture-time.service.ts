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

import { ProjectInformationList } from '../models/project-information-list';
import { TimeCaptureEditModel } from '../models/time-capture-edit-model';

@Injectable({
  providedIn: 'root'
})
export class CaptureTimeService extends BaseService {
  constructor(config: ApiConfiguration, http: HttpClient) {
    super(config, http);
  }

  /**
   * Path part for operation apiCaptureTimeGetProjectInformationListGet
   */
  static readonly ApiCaptureTimeGetProjectInformationListGetPath =
    '/api/CaptureTime/GetProjectInformationList';

  /**
   * This method provides access to the full `HttpResponse`, allowing access to response headers.
   * To access only the response body, use `apiCaptureTimeGetProjectInformationListGet$Plain()` instead.
   *
   * This method doesn't expect any request body.
   */
  apiCaptureTimeGetProjectInformationListGet$Plain$Response(params?: {
    context?: HttpContext;
  }): Observable<StrictHttpResponse<Array<ProjectInformationList>>> {
    const rb = new RequestBuilder(
      this.rootUrl,
      CaptureTimeService.ApiCaptureTimeGetProjectInformationListGetPath,
      'get'
    );
    if (params) {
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
          return r as StrictHttpResponse<Array<ProjectInformationList>>;
        })
      );
  }

  /**
   * This method provides access to only to the response body.
   * To access the full response (for headers, for example), `apiCaptureTimeGetProjectInformationListGet$Plain$Response()` instead.
   *
   * This method doesn't expect any request body.
   */
  apiCaptureTimeGetProjectInformationListGet$Plain(params?: {
    context?: HttpContext;
  }): Observable<Array<ProjectInformationList>> {
    return this.apiCaptureTimeGetProjectInformationListGet$Plain$Response(params).pipe(
      map(
        (r: StrictHttpResponse<Array<ProjectInformationList>>) =>
          r.body as Array<ProjectInformationList>
      )
    );
  }

  /**
   * This method provides access to the full `HttpResponse`, allowing access to response headers.
   * To access only the response body, use `apiCaptureTimeGetProjectInformationListGet$Json()` instead.
   *
   * This method doesn't expect any request body.
   */
  apiCaptureTimeGetProjectInformationListGet$Json$Response(params?: {
    context?: HttpContext;
  }): Observable<StrictHttpResponse<Array<ProjectInformationList>>> {
    const rb = new RequestBuilder(
      this.rootUrl,
      CaptureTimeService.ApiCaptureTimeGetProjectInformationListGetPath,
      'get'
    );
    if (params) {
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
          return r as StrictHttpResponse<Array<ProjectInformationList>>;
        })
      );
  }

  /**
   * This method provides access to only to the response body.
   * To access the full response (for headers, for example), `apiCaptureTimeGetProjectInformationListGet$Json$Response()` instead.
   *
   * This method doesn't expect any request body.
   */
  apiCaptureTimeGetProjectInformationListGet$Json(params?: {
    context?: HttpContext;
  }): Observable<Array<ProjectInformationList>> {
    return this.apiCaptureTimeGetProjectInformationListGet$Json$Response(params).pipe(
      map(
        (r: StrictHttpResponse<Array<ProjectInformationList>>) =>
          r.body as Array<ProjectInformationList>
      )
    );
  }

  /**
   * Path part for operation apiCaptureTimeUpdateTimeCapturePost
   */
  static readonly ApiCaptureTimeUpdateTimeCapturePostPath = '/api/CaptureTime/UpdateTimeCapture';

  /**
   * This method provides access to the full `HttpResponse`, allowing access to response headers.
   * To access only the response body, use `apiCaptureTimeUpdateTimeCapturePost()` instead.
   *
   * This method sends `application/*+json` and handles request body of type `application/*+json`.
   */
  apiCaptureTimeUpdateTimeCapturePost$Response(params?: {
    context?: HttpContext;
    body?: TimeCaptureEditModel;
  }): Observable<StrictHttpResponse<void>> {
    const rb = new RequestBuilder(
      this.rootUrl,
      CaptureTimeService.ApiCaptureTimeUpdateTimeCapturePostPath,
      'post'
    );
    if (params) {
      rb.body(params.body, 'application/*+json');
    }

    return this.http
      .request(
        rb.build({
          responseType: 'text',
          accept: '*/*',
          context: params?.context
        })
      )
      .pipe(
        filter((r: any) => r instanceof HttpResponse),
        map((r: HttpResponse<any>) => {
          return (r as HttpResponse<any>).clone({ body: undefined }) as StrictHttpResponse<void>;
        })
      );
  }

  /**
   * This method provides access to only to the response body.
   * To access the full response (for headers, for example), `apiCaptureTimeUpdateTimeCapturePost$Response()` instead.
   *
   * This method sends `application/*+json` and handles request body of type `application/*+json`.
   */
  apiCaptureTimeUpdateTimeCapturePost(params?: {
    context?: HttpContext;
    body?: TimeCaptureEditModel;
  }): Observable<void> {
    return this.apiCaptureTimeUpdateTimeCapturePost$Response(params).pipe(
      map((r: StrictHttpResponse<void>) => r.body as void)
    );
  }
}
