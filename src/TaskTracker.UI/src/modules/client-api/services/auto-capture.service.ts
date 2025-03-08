/* tslint:disable */
import { Injectable } from '@angular/core';
import { HttpClient, HttpRequest, HttpResponse, HttpHeaders } from '@angular/common/http';
import { BaseService as __BaseService } from '../base-service';
import { ApiConfiguration as __Configuration } from '../api-configuration';
import { StrictHttpResponse as __StrictHttpResponse } from '../strict-http-response';
import { Observable as __Observable } from 'rxjs';
import { map as __map, filter as __filter } from 'rxjs/operators';

import { AutoCaptureListModel } from '../models/auto-capture-list-model';
import { AutoCaptureEditModel } from '../models/auto-capture-edit-model';
@Injectable({
  providedIn: 'root',
})
class AutoCaptureService extends __BaseService {
  static readonly GetAutoCaptureListPath = '/api/AutoCapture/GetAutoCaptureList';
  static readonly UpdateAutoCaptureItemPath = '/api/AutoCapture/UpdateAutoCaptureItem';
  static readonly DeleteAutoCaptureItemPath = '/api/AutoCapture/DeleteAutoCaptureItem';

  constructor(
    config: __Configuration,
    http: HttpClient
  ) {
    super(config, http);
  }
  GetAutoCaptureListResponse(): __Observable<__StrictHttpResponse<Array<AutoCaptureListModel>>> {
    let __params = this.newParams();
    let __headers = new HttpHeaders();
    let __body: any = null;
    let req = new HttpRequest<any>(
      'GET',
      this.rootUrl + `/api/AutoCapture/GetAutoCaptureList`,
      __body,
      {
        headers: __headers,
        params: __params,
        responseType: 'json'
      });

    return this.http.request<any>(req).pipe(
      __filter(_r => _r instanceof HttpResponse),
      __map((_r) => {
        return _r as __StrictHttpResponse<Array<AutoCaptureListModel>>;
      })
    );
  }  GetAutoCaptureList(): __Observable<Array<AutoCaptureListModel>> {
    return this.GetAutoCaptureListResponse().pipe(
      __map(_r => _r.body as Array<AutoCaptureListModel>)
    );
  }

  /**
   * @param model undefined
   */
  UpdateAutoCaptureItemResponse(model: AutoCaptureEditModel): __Observable<__StrictHttpResponse<null>> {
    let __params = this.newParams();
    let __headers = new HttpHeaders();
    let __body: any = null;
    __body = model;
    let req = new HttpRequest<any>(
      'POST',
      this.rootUrl + `/api/AutoCapture/UpdateAutoCaptureItem`,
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
  UpdateAutoCaptureItem(model: AutoCaptureEditModel): __Observable<null> {
    return this.UpdateAutoCaptureItemResponse(model).pipe(
      __map(_r => _r.body as null)
    );
  }

  /**
   * @param id undefined
   */
  DeleteAutoCaptureItemResponse(id?: number): __Observable<__StrictHttpResponse<null>> {
    let __params = this.newParams();
    let __headers = new HttpHeaders();
    let __body: any = null;
    if (id != null) __params = __params.set('id', id.toString());
    let req = new HttpRequest<any>(
      'DELETE',
      this.rootUrl + `/api/AutoCapture/DeleteAutoCaptureItem`,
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
   * @param id undefined
   */
  DeleteAutoCaptureItem(id?: number): __Observable<null> {
    return this.DeleteAutoCaptureItemResponse(id).pipe(
      __map(_r => _r.body as null)
    );
  }
}

module AutoCaptureService {
}

export { AutoCaptureService }
