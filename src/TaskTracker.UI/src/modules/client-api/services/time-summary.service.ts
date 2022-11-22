/* tslint:disable */
import { Injectable } from '@angular/core';
import { HttpClient, HttpRequest, HttpResponse, HttpHeaders } from '@angular/common/http';
import { BaseService as __BaseService } from '../base-service';
import { ApiConfiguration as __Configuration } from '../api-configuration';
import { StrictHttpResponse as __StrictHttpResponse } from '../strict-http-response';
import { Observable as __Observable } from 'rxjs';
import { map as __map, filter as __filter } from 'rxjs/operators';

import { TimeSummaryItemModel } from '../models/time-summary-item-model';
@Injectable({
  providedIn: 'root'
})
class TimeSummaryService extends __BaseService {
  static readonly GetTimeSummaryItemPath = '/api/TimeSummary/GetTimeSummaryItem';

  constructor(config: __Configuration, http: HttpClient) {
    super(config, http);
  }

  /**
   * @param date undefined
   */
  GetTimeSummaryItemResponse(
    date?: null | string
  ): __Observable<__StrictHttpResponse<TimeSummaryItemModel>> {
    let __params = this.newParams();
    let __headers = new HttpHeaders();
    let __body: any = null;
    if (date != null) __params = __params.set('date', date.toString());
    let req = new HttpRequest<any>(
      'GET',
      this.rootUrl + `/api/TimeSummary/GetTimeSummaryItem`,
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
  GetTimeSummaryItem(date?: null | string): __Observable<TimeSummaryItemModel> {
    return this.GetTimeSummaryItemResponse(date).pipe(
      __map((_r) => _r.body as TimeSummaryItemModel)
    );
  }
}

module TimeSummaryService {}

export { TimeSummaryService };
