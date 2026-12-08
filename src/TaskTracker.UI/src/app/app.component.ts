import { Component, OnInit, ChangeDetectionStrategy } from '@angular/core';
import { GlobalConfigurationService, VersionService } from '../modules/client-api/services';
import { Observable } from 'rxjs';
import { ThemeService } from './services/theme.service';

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

  constructor(
    private _versionService: VersionService,
    private _globalConfigurationService: GlobalConfigurationService,
    private _themeService: ThemeService
  ) {}

  ngOnInit(): void {
    this.betaEndDate$ = this._versionService.getBetaEndDate();
    this.versionNumber$ = this._versionService.getVersionNumber();
    this._globalConfigurationService.getGlobalConfigurationSettings().subscribe((settings) => {
      this._themeService.applyTheme(settings.theme);
    });
  }
}
