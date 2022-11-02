import { Component, Input, OnChanges, OnInit, SimpleChanges } from '@angular/core';
import { CaptureViewListModel } from '../../../modules/client-api/models/capture-view-list-model';
import { CaptureViewService } from '../../../modules/client-api/services/capture-view.service';
import { DateHelpers } from '../../../helpers/date-helpers';

@Component({
  selector: 'app-capture-preview-component',
  templateUrl: './capture-preview-component.component.html',
  styleUrls: ['./capture-preview-component.component.css']
})
export class CapturePreviewComponentComponent implements OnInit, OnChanges {
  @Input() task!: CaptureViewListModel | undefined;
  screenshot: string | undefined;
  activityTimeInHours: string = '';

  constructor(private _captureViewService: CaptureViewService) {}

  ngOnChanges(changes: SimpleChanges) {
    this.getScreenshot();
    let timeInMinutes = this.task?.timeInMinutes ?? 0;
    this.activityTimeInHours = DateHelpers.ConvertMinutesToHoursFormat(timeInMinutes);
  }

  ngOnInit(): void {
    this.getScreenshot();
  }

  private getScreenshot() {
    if (this.task === undefined) return;
    this.screenshot = undefined;
    this._captureViewService
      .apiCaptureViewGetScreenshotTimeCaptureIdGet$Json({ timeCaptureID: this.task.timeCaptureID! })
      .subscribe((screenshot) => {
        if (screenshot !== null) {
          this.screenshot = 'data:image/jpeg;base64,' + screenshot.screenshotData;
        }
      });
  }
}
