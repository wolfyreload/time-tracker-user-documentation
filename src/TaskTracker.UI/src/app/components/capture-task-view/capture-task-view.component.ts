import { Component, Input, OnChanges, OnInit, SimpleChanges } from '@angular/core';
import { CaptureViewListModel } from '../../../modules/client-api/models/capture-view-list-model';
import { CaptureViewService } from '../../../modules/client-api/services/capture-view.service';
import { DateHelpers } from '../../../helpers/date-helpers';

@Component({
  selector: 'app-capture-task-view-component',
  templateUrl: './capture-task-view.component.html',
  styleUrls: ['./capture-task-view.component.css']
})
export class CaptureTaskViewComponent implements OnInit, OnChanges {
  @Input() task!: CaptureViewListModel | undefined;
  @Input() header: string = '';
  screenshot: string | undefined;

  constructor(private _captureViewService: CaptureViewService) {}

  ngOnChanges(changes: SimpleChanges) {
    this.getScreenshot();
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
        this.screenshot = undefined;
        if (screenshot !== null) {
          this.screenshot = 'data:image/jpeg;base64,' + screenshot.screenshotData;
        }
      });
  }
}
