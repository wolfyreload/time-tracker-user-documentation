import { Component, OnInit } from '@angular/core';
import { VersionService } from '../modules/client-api/services';
import { PrimeNGConfig } from 'primeng/api';

@Component({
    selector: 'app-root',
    templateUrl: './app.component.html',
    styleUrls: ['./app.component.css'],
    standalone: false
})
export class AppComponent implements OnInit {
  betaEndDate: string;
  versionNumber: string;

  constructor(
    private _versionService: VersionService,
    private _primengConfig: PrimeNGConfig
  ) {
    this.betaEndDate = '';
    this.versionNumber = '';
  }

  ngOnInit(): void {
    this._primengConfig.ripple = true;

    this._versionService
      .GetBetaEndDate()
      .subscribe((betaEndDate) => (this.betaEndDate = betaEndDate));

    this._versionService
      .GetVersionNumber()
      .subscribe((versionNumber) => (this.versionNumber = versionNumber));
  }
}
