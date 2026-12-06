// noinspection JSIgnoredPromiseFromCall

import {
  Component,
  Inject,
  LOCALE_ID,
  OnInit,
  ChangeDetectorRef,
  ChangeDetectionStrategy
} from '@angular/core';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { formatDate, NgForOf, NgIf } from '@angular/common';
import { ToolbarModule } from '@openng/optimus-ui/toolbar';
import { DatePickerModule } from '@openng/optimus-ui/datepicker';
import { FormsModule } from '@angular/forms';
import { CardModule } from '@openng/optimus-ui/card';
import { TableModule } from '@openng/optimus-ui/table';
import { CaptureTimeBulkService } from '../../../modules/client-api/services/capture-time-bulk.service';
import { TimeCaptureBulkDeleteModel } from '../../../modules/client-api/models/time-capture-bulk-delete-model';
import { ConfirmPopupModule } from '@openng/optimus-ui/confirmpopup';
import { ConfirmationService } from '@openng/optimus-ui/api';
import { BulkCaptureTimeComponent } from '../../components/bulk-capture-time/bulk-capture-time.component';
import { TimeCaptureBulkItemModel } from '../../../modules/client-api/models/time-capture-bulk-item-model';
import { TimeSummaryService } from '../../../modules/client-api/services/time-summary.service';
import { TimeSummaryListModel } from '../../../modules/client-api/models/time-summary-list-model';
import { TimeHelpers } from '../../../helpers/time-helpers';
import { FileDownloadHelpers } from '../../../helpers/file-download-helpers';
import { ButtonModule } from '@openng/optimus-ui/button';
import { HourglassIntegrationService } from '../../../modules/client-api/services/hourglass-integration.service';
import { MessageServiceWrapper } from '../../services/message-service-wrapper.service';

@Component({
  selector: 'app-time-summary-day-page',
  templateUrl: './time-summary-day-page.component.html',
  styleUrls: ['./time-summary-day-page.component.css'],
  changeDetection: ChangeDetectionStrategy.Eager,
  imports: [
    ToolbarModule,
    DatePickerModule,
    FormsModule,
    CardModule,
    TableModule,
    NgForOf,
    ConfirmPopupModule,
    BulkCaptureTimeComponent,
    NgIf,
    RouterLink,
    ButtonModule
  ]
})
export class TimeSummaryDayPageComponent implements OnInit {
  items!: TimeSummaryListModel[];

  cols: any[];
  selectedDate: string;
  totalHours: string = '';
  totalHoursRounded: string = '';
  bulkUpdateData: TimeCaptureBulkItemModel | undefined;
  isHourglassIntegrationEnabled: boolean = false;
  isCapturingHourglassTime: boolean = false;
  isExportingXlsx: boolean = false;

  constructor(
    @Inject(LOCALE_ID) private locale: string,
    private _timeSummaryService: TimeSummaryService,
    private _captureTimeBulkService: CaptureTimeBulkService,
    private _activatedRoute: ActivatedRoute,
    private _router: Router,
    private _confirmationService: ConfirmationService,
    private _hourglassIntegrationService: HourglassIntegrationService,
    private _messageServiceWrapper: MessageServiceWrapper,
    private _cdr: ChangeDetectorRef
  ) {
    this.selectedDate = this._activatedRoute.snapshot.params['date'];
    if (this.selectedDate === undefined) {
      this.selectedDate = formatDate(Date.now(), 'yyyy-MM-dd', this.locale);
    }

    this.cols = [
      { field: 'startTime', header: 'Time Started' },
      { field: 'clientName', header: 'Client' },
      { field: 'projectName', header: 'Project' },
      { field: 'activityName', header: 'Activity' },
      { field: 'ticketNumber', header: 'Ticket Number' },
      { field: 'taskDescription', header: 'Description' },
      { field: 'timeTakenInHoursFormat', header: 'Time Taken' },
      { field: 'timeTakenInHoursRoundedFormat', header: 'Time Taken Round Up' }
    ];
  }

  private refreshTasks() {
    this.refreshList();
  }

  private checkHourglassIntegration() {
    this._hourglassIntegrationService.getHourglassIntegrationSettings().subscribe((settings) => {
      this.isHourglassIntegrationEnabled = settings.enableIntegration ?? false;
      this._cdr.detectChanges();
    });
  }

  private refreshList() {
    this._timeSummaryService
      .getTimeSummaryForDay({ date: this.selectedDate })
      .subscribe((exportData) => {
        if (exportData.itemList === undefined) return;
        let totalMinutes = TimeHelpers.GetTotalMinutes(exportData.itemList);
        let totalMinutesRoundUp = TimeHelpers.GetTotalMinutesRounded(exportData.itemList);
        this.totalHours = TimeHelpers.MinutesToHoursFormat(totalMinutes);
        this.totalHoursRounded = TimeHelpers.MinutesToHoursFormat(totalMinutesRoundUp);
        this.items = exportData.itemList;
        this._cdr.detectChanges();
      });
  }

  onBackClick() {
    let date = new Date(this.selectedDate);
    date.setDate(date.getDate() - 1);
    this.selectedDate = formatDate(date, 'yyyy-MM-dd', this.locale);
    this.refreshTasks();
  }

  onForwardClick() {
    let date = new Date(this.selectedDate);
    date.setDate(date.getDate() + 1);
    this.selectedDate = formatDate(date, 'yyyy-MM-dd', this.locale);
    this.refreshTasks();
  }

  calendarChangeEventHandler() {
    this.refreshTasks();
  }

  ngOnInit(): void {
    this.refreshTasks();
    this.checkHourglassIntegration();
  }

  backEventHandler() {
    this._router.navigateByUrl('/capture/' + this.selectedDate);
  }

  onRowEdit(timeItem: TimeSummaryListModel) {
    this.bulkUpdateData = timeItem;
  }

  onRowDelete(event: Event, timeItem: TimeSummaryListModel) {
    this._confirmationService.confirm({
      target: event.target!,
      message: 'Are you sure that you want to delete this entry?',
      icon: 'pi pi-exclamation-triangle',
      accept: () => {
        let model: TimeCaptureBulkDeleteModel = timeItem as any;
        model.date = this.selectedDate;
        this._captureTimeBulkService.bulkDeleteTimeCapture({ body: model }).subscribe(() => {
          this.refreshList();
        });
      }
    });
  }

  bulkCaptureUpdateHandler() {
    this.refreshList();
    this.bulkUpdateData = undefined;
  }

  bulkCaptureCloseHandler() {
    this.bulkUpdateData = undefined;
  }

  onFilter(event: any) {
    let filteredRows = event.filteredValue as TimeSummaryListModel[];
    let totalMinutes = TimeHelpers.GetTotalMinutes(filteredRows);
    let totalMinutesRoundUp = TimeHelpers.GetTotalMinutesRounded(filteredRows);
    this.totalHours = TimeHelpers.MinutesToHoursFormat(totalMinutes);
    this.totalHoursRounded = TimeHelpers.MinutesToHoursFormat(totalMinutesRoundUp);
  }

  onCaptureHourglassClick() {
    if (!this.isHourglassIntegrationEnabled) {
      this._messageServiceWrapper.AddWarningMessage('Hourglass integration is not enabled');
      return;
    }

    this.isCapturingHourglassTime = true;
    this._hourglassIntegrationService
      .captureHourglassTimeForDay({ date: this.selectedDate })
      .subscribe({
        next: (result) => {
          this.isCapturingHourglassTime = false;
          if (result) {
            this._messageServiceWrapper.AddSuccessMessage(result);
            this.refreshList(); // Refresh the list to show newly captured items
          }
        },
        error: (error) => {
          this.isCapturingHourglassTime = false;
          this._messageServiceWrapper.AddErrorMessage(
            'Failed to capture Hourglass time: ' + error.message
          );
        }
      });
  }

  onExportXlsxClick() {
    this.isExportingXlsx = true;
    this._timeSummaryService
      .exportTimeSummaryForDayXlsx$Response({ date: this.selectedDate })
      .subscribe({
        next: (response) => {
          this.isExportingXlsx = false;
          const fileName = FileDownloadHelpers.fileNameFromContentDisposition(
            response.headers.get('content-disposition'),
            `time-summary-${this.selectedDate}.xlsx`
          );
          FileDownloadHelpers.downloadBlob(response.body, fileName);
          this._cdr.detectChanges();
        },
        error: (error) => {
          this.isExportingXlsx = false;
          this._messageServiceWrapper.AddErrorMessage(
            'Failed to export summary: ' + (error.message ?? 'Unknown error')
          );
          this._cdr.detectChanges();
        }
      });
  }
}
