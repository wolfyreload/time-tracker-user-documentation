// noinspection JSIgnoredPromiseFromCall

import { Injectable } from '@angular/core';
import { HttpRequest, HttpHandler, HttpEvent, HttpInterceptor } from '@angular/common/http';
import { Observable, tap } from 'rxjs';
import { Router } from '@angular/router';

@Injectable()
export class ErrorInterceptor implements HttpInterceptor {
  constructor(private _router: Router) {}

  intercept(request: HttpRequest<any>, next: HttpHandler): Observable<HttpEvent<any>> {
    return next.handle(request).pipe(
      tap({
        next: (x) => x,
        error: (err) => {
          let statusCode = err.status;
          if (statusCode === 403) {
            this._router.navigateByUrl('/beta-expired');
          }
        }
      })
    );
  }
}
