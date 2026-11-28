import {
  ChangeDetectorRef,
  Component,
  Input,
  OnChanges,
  OnInit,
  SimpleChanges,
  ChangeDetectionStrategy
} from '@angular/core';
import { CaptureViewListModel } from '../../../modules/client-api/models/capture-view-list-model';
import { CaptureViewService } from '../../../modules/client-api/services/capture-view.service';
import { DateHelpers } from '../../../helpers/date-helpers';
import { CardModule } from '@openng/optimus-ui/card';
import { DatePipe, NgIf } from '@angular/common';
import { DialogModule } from '@openng/optimus-ui/dialog';
import { ContextMenuModule } from '@openng/optimus-ui/contextmenu';
import { MenuItem } from '@openng/optimus-ui/api';

@Component({
  selector: 'app-capture-task-view-component',
  templateUrl: './capture-task-view.component.html',
  styleUrls: ['./capture-task-view.component.css'],
  changeDetection: ChangeDetectionStrategy.Eager,
  imports: [CardModule, NgIf, DialogModule, DatePipe, ContextMenuModule]
})
export class CaptureTaskViewComponent implements OnInit, OnChanges {
  @Input() task!: CaptureViewListModel | undefined;
  @Input() header: string = '';
  @Input() showStartTime: boolean = false;
  @Input() showEndTime: boolean = false;
  @Input() showActivityLength: boolean = false;
  @Input() componentStyle: string = 'half-width';
  screenshot: string | undefined;
  activityTimeInHours: string = '';
  showImageDialog: boolean = false;
  contextMenuItems: MenuItem[] = [
    {
      label: 'Delete Screenshot',
      icon: 'pi pi-fw pi-trash',
      command: () => this.deleteScreenshot()
    }
  ];

  constructor(
    private _captureViewService: CaptureViewService,
    private _cdr: ChangeDetectorRef
  ) {}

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
      .getScreenshot({ timeCaptureID: this.task.timeCaptureID! })
      .subscribe((screenshot) => {
        this.screenshot = undefined;
        if (screenshot !== null) {
          this.screenshot = 'data:image/jpeg;base64,' + screenshot.screenshotData;
        }
        this._cdr.detectChanges();
      });
  }

  showImageDialogHandler() {
    this.showImageDialog = true;
  }

  closeImageDialogHandler() {
    this.showImageDialog = false;
  }

  private deleteScreenshot() {
    this._captureViewService
      .deleteScreenshot({ timeCaptureID: this.task?.timeCaptureID! })
      .subscribe(() => {
        this.screenshot = undefined;
      });
  }
}
