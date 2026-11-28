import { Component, OnInit, ChangeDetectionStrategy } from '@angular/core';
import { VersionService } from '../modules/client-api/services';
import { Observable } from 'rxjs';

@Component({
  selector: 'app-root',
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.css'],
  changeDetection: ChangeDetectionStrategy.Eager,
  standalone: false
})
export class AppComponent implements OnInit {
  betaEndDate$!: Observable<string>;
  versionNumber$!: Observable<string>;

  constructor(private _versionService: VersionService) {}

  ngOnInit(): void {
    this.betaEndDate$ = this._versionService.getBetaEndDate();
    this.versionNumber$ = this._versionService.getVersionNumber();
  }
}
