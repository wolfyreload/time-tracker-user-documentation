import {
  ChangeDetectorRef,
  Component,
  EventEmitter,
  HostListener,
  Input,
  OnChanges,
  OnInit,
  Output,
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
  selector: 'app-capture-task-preview-component',
  templateUrl: './capture-task-preview.component.html',
  styleUrls: ['./capture-task-preview.component.css'],
  changeDetection: ChangeDetectionStrategy.Eager,
  imports: [CardModule, NgIf, DialogModule, DatePipe, ContextMenuModule]
})
export class CaptureTaskPreviewComponent implements OnInit, OnChanges {
  @Input() task!: CaptureViewListModel | undefined;
  @Input() header: string = '';
  @Input() showStartTime: boolean = false;
  @Input() showEndTime: boolean = false;
  @Input() showActivityLength: boolean = false;
  @Input() componentStyle: string = 'half-width';
  @Input() closable: boolean = false;
  @Output() closed = new EventEmitter<void>();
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
  private screenshotTimer: any;
  private readonly HOVER_DELAY_MS = 50;

  constructor(
    private _captureViewService: CaptureViewService,
    private _cdr: ChangeDetectorRef
  ) {}

  ngOnChanges(changes: SimpleChanges) {
    // Clear any existing timer when task changes
    this.clearScreenshotTimer();
    let timeInMinutes = this.task?.timeInMinutes ?? 0;
    this.activityTimeInHours = DateHelpers.ConvertMinutesToHoursFormat(timeInMinutes);
    // Start a new timer instead of immediately fetching
    this.startScreenshotTimer();
  }

  ngOnInit(): void {
    this.startScreenshotTimer();
  }

  private startScreenshotTimer() {
    this.clearScreenshotTimer();
    if (this.task === undefined) return;

    this.screenshotTimer = setTimeout(() => {
      this.getScreenshot();
    }, this.HOVER_DELAY_MS);
  }

  private clearScreenshotTimer() {
    if (this.screenshotTimer) {
      clearTimeout(this.screenshotTimer);
      this.screenshotTimer = null;
    }
  }

  ngOnDestroy() {
    this.clearScreenshotTimer();
  }

  private getScreenshot() {
    if (this.task === undefined) return;
    this.screenshot = undefined;
    this._captureViewService.getScreenshot({ timeCaptureID: this.task.timeCaptureID! }).subscribe({
      next: (screenshot) => {
        if (screenshot !== null) {
          this.screenshot = 'data:image/jpeg;base64,' + screenshot.screenshotData;
        }
        this._cdr.detectChanges();
      },
      error: () => {
        // Handle error if needed
      }
    });
  }

  showImageDialogHandler() {
    this.showImageDialog = true;
  }

  closeImageDialogHandler() {
    this.showImageDialog = false;
  }

  onCloseClick(event: Event) {
    event.preventDefault();
    event.stopPropagation();
    this.closed.emit();
  }

  @HostListener('document:keydown.escape')
  onEscape() {
    if (!this.closable) return;
    if (this.showImageDialog) {
      this.showImageDialog = false;
      return;
    }
    this.closed.emit();
  }

  private deleteScreenshot() {
    this._captureViewService
      .deleteScreenshot({ timeCaptureID: this.task?.timeCaptureID! })
      .subscribe(() => {
        this.screenshot = undefined;
      });
  }
}
