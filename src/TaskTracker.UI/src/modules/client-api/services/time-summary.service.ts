/* tslint:disable */
import { Injectable } from '@angular/core';
import { HttpClient, HttpRequest, HttpResponse, HttpHeaders } from '@angular/common/http';
import { BaseService as __BaseService } from '../base-service';
import { ApiConfiguration as __Configuration } from '../api-configuration';
import { StrictHttpResponse as __StrictHttpResponse } from '../strict-http-response';
import { Observable as __Observable } from 'rxjs';
import { map as __map, filter as __filter } from 'rxjs/operators';

import { TimeSummaryItemModel } from '../models/time-summary-item-model';
import { TimeSummaryMonthItemModel } from '../models/time-summary-month-item-model';
@Injectable({
  providedIn: 'root'
})
class TimeSummaryService extends __BaseService {
  static readonly GetTimeSummaryForDayPath = '/api/TimeSummary/GetTimeSummaryForDay';
  static readonly GetTimeSummaryForMonthPath = '/api/TimeSummary/GetTimeSummaryForMonth';

  constructor(config: __Configuration, http: HttpClient) {
    super(config, http);
  }

  /**
   * @param date undefined
   */
  GetTimeSummaryForDayResponse(
    date?: null | string
  ): __Observable<__StrictHttpResponse<TimeSummaryItemModel>> {
    let __params = this.newParams();
    let __headers = new HttpHeaders();
    let __body: any = null;
    if (date != null) __params = __params.set('date', date.toString());
    let req = new HttpRequest<any>(
      'GET',
      this.rootUrl + `/api/TimeSummary/GetTimeSummaryForDay`,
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
        return _r as __StrictHttpResponse<TimeSummaryItemModel>;
      })
    );
  }
  /**
   * @param date undefined
   */
  GetTimeSummaryForDay(date?: null | string): __Observable<TimeSummaryItemModel> {
    return this.GetTimeSummaryForDayResponse(date).pipe(
      __map((_r) => _r.body as TimeSummaryItemModel)
    );
  }

  /**
   * @param params The `TimeSummaryService.GetTimeSummaryForMonthParams` containing the following parameters:
   *
   * - `startDate`:
   *
   * - `endDate`:
   */
  GetTimeSummaryForMonthResponse(
    params: TimeSummaryService.GetTimeSummaryForMonthParams
  ): __Observable<__StrictHttpResponse<TimeSummaryMonthItemModel>> {
    let __params = this.newParams();
    let __headers = new HttpHeaders();
    let __body: any = null;
    if (params.startDate != null) __params = __params.set('startDate', params.startDate.toString());
    if (params.endDate != null) __params = __params.set('endDate', params.endDate.toString());
    let req = new HttpRequest<any>(
      'GET',
      this.rootUrl + `/api/TimeSummary/GetTimeSummaryForMonth`,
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
        return _r as __StrictHttpResponse<TimeSummaryMonthItemModel>;
      })
    );
  }
  /**
   * @param params The `TimeSummaryService.GetTimeSummaryForMonthParams` containing the following parameters:
   *
   * - `startDate`:
   *
   * - `endDate`:
   */
  GetTimeSummaryForMonth(
    params: TimeSummaryService.GetTimeSummaryForMonthParams
  ): __Observable<TimeSummaryMonthItemModel> {
    return this.GetTimeSummaryForMonthResponse(params).pipe(
      __map((_r) => _r.body as TimeSummaryMonthItemModel)
    );
  }
}

module TimeSummaryService {
  /**
   * Parameters for GetTimeSummaryForMonth
   */
  export interface GetTimeSummaryForMonthParams {
    startDate?: null | string;
    endDate?: null | string;
  }
}

export { TimeSummaryService };
