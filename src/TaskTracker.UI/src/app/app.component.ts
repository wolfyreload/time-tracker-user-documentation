import { Component, OnInit } from '@angular/core';
import { VersionService } from '../modules/client-api/services';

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
  ) {
    this.betaEndDate = '';
    this.versionNumber = '';
  }

  ngOnInit(): void {
    this._versionService
      .GetBetaEndDate()
      .subscribe((betaEndDate) => (this.betaEndDate = betaEndDate));

    this._versionService
      .GetVersionNumber()
      .subscribe((versionNumber) => (this.versionNumber = versionNumber));
  }
}
