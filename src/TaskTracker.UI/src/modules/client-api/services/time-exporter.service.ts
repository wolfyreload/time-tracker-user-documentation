/* tslint:disable */
import { Injectable } from '@angular/core';
import { HttpClient, HttpRequest, HttpResponse, HttpHeaders } from '@angular/common/http';
import { BaseService as __BaseService } from '../base-service';
import { ApiConfiguration as __Configuration } from '../api-configuration';
import { StrictHttpResponse as __StrictHttpResponse } from '../strict-http-response';
import { Observable as __Observable } from 'rxjs';
import { map as __map, filter as __filter } from 'rxjs/operators';

import { TimeExporterItemModel } from '../models/time-exporter-item-model';
@Injectable({
  providedIn: 'root'
})
class TimeExporterService extends __BaseService {
  static readonly GetTimeExportItemPath = '/api/TimeExporter/GetTimeExportItem';

  constructor(config: __Configuration, http: HttpClient) {
    super(config, http);
  }

  /**
   * @param date undefined
   */
  GetTimeExportItemResponse(
    date?: null | string
  ): __Observable<__StrictHttpResponse<TimeExporterItemModel>> {
    let __params = this.newParams();
    let __headers = new HttpHeaders();
    let __body: any = null;
    if (date != null) __params = __params.set('date', date.toString());
    let req = new HttpRequest<any>(
      'GET',
      this.rootUrl + `/api/TimeExporter/GetTimeExportItem`,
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
        return _r as __StrictHttpResponse<TimeExporterItemModel>;
      })
    );
  }
  /**
   * @param date undefined
   */
  GetTimeExportItem(date?: null | string): __Observable<TimeExporterItemModel> {
    return this.GetTimeExportItemResponse(date).pipe(
      __map((_r) => _r.body as TimeExporterItemModel)
    );
  }
}

module TimeExporterService {}

export { TimeExporterService };
