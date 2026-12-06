// noinspection JSIgnoredPromiseFromCall

import {
  ChangeDetectorRef,
  Component,
  Inject,
  LOCALE_ID,
  OnInit,
  ChangeDetectionStrategy
} from '@angular/core';
import { Router } from '@angular/router';
import { formatDate, NgForOf } from '@angular/common';
import { ToolbarModule } from '@openng/optimus-ui/toolbar';
import { DatePickerModule } from '@openng/optimus-ui/datepicker';
import { FormsModule } from '@angular/forms';
import { CardModule } from '@openng/optimus-ui/card';
import { TableModule } from '@openng/optimus-ui/table';
import { TimeSummaryService } from '../../../modules/client-api/services/time-summary.service';
import { TimeSummaryListModel } from '../../../modules/client-api/models/time-summary-list-model';
import { TimeHelpers } from '../../../helpers/time-helpers';
import { FileDownloadHelpers } from '../../../helpers/file-download-helpers';
import { ButtonModule } from '@openng/optimus-ui/button';
import { MessageServiceWrapper } from '../../services/message-service-wrapper.service';

@Component({
  selector: 'app-time-summary-month-page',
  templateUrl: './time-summary-month-page.component.html',
  styleUrls: ['./time-summary-month-page.component.css'],
  changeDetection: ChangeDetectionStrategy.Eager,
  imports: [
    ToolbarModule,
    DatePickerModule,
    FormsModule,
    CardModule,
    TableModule,
    NgForOf,
    ButtonModule
  ]
})
export class TimeSummaryMonthPageComponent implements OnInit {
  items!: TimeSummaryListModel[];

  cols: any[];
  startDate: string;
  endDate: string;
  totalHours: string = '';
  totalHoursRoundUp: string = '';
  isExportingXlsx: boolean = false;

  constructor(
    @Inject(LOCALE_ID) private locale: string,
    private _timeSummaryService: TimeSummaryService,
    private _router: Router,
    private _messageServiceWrapper: MessageServiceWrapper,
    private _cdr: ChangeDetectorRef
  ) {
    this.startDate = formatDate(this.getFirstDayOfMonth(), 'yyyy-MM-dd', this.locale);
    this.endDate = formatDate(this.getLastDayOfMonth(), 'yyyy-MM-dd', this.locale);

    this.cols = [
      { field: 'clientName', header: 'Client' },
      { field: 'projectName', header: 'Project' },
      { field: 'activityName', header: 'Activity' },
      { field: 'timeTakenInHoursFormat', header: 'Time Taken' },
      { field: 'timeTakenInHoursRoundedFormat', header: 'Time Taken Round Up' }
    ];
  }

  private getFirstDayOfMonth(): number {
    let startDate = new Date();
    let newDate = new Date(startDate.getFullYear(), startDate.getMonth(), 1);
    return newDate.getTime();
  }

  private getLastDayOfMonth(): number {
    let startDate = new Date(this.getFirstDayOfMonth());
    let firstDayNextMonth = new Date(startDate.setMonth(startDate.getMonth() + 1));
    let lastDayOfMonth = new Date(firstDayNextMonth.setMinutes(firstDayNextMonth.getMinutes() - 1));
    return lastDayOfMonth.getTime();
  }

  private refreshTasks() {
    this.refreshList();
  }

  private refreshList() {
    this._timeSummaryService
      .getTimeSummaryForMonth({
        startDate: this.startDate,
        endDate: this.endDate
      })
      .subscribe((exportData) => {
        if (exportData.itemList === undefined) return;
        let totalMinutes = TimeHelpers.GetTotalMinutes(exportData.itemList);
        let totalMinutesRoundUp = TimeHelpers.GetTotalMinutesRounded(exportData.itemList);
        this.totalHours = TimeHelpers.MinutesToHoursFormat(totalMinutes);
        this.totalHoursRoundUp = TimeHelpers.MinutesToHoursFormat(totalMinutesRoundUp);
        this.items = exportData.itemList;
        this._cdr.detectChanges();
      });
  }

  calendarChangeEventHandler() {
    this.refreshTasks();
  }

  ngOnInit(): void {
    this.refreshTasks();
  }

  backEventHandler() {
    this._router.navigateByUrl('/capture');
  }

  onFilter(event: any) {
    let filteredRows = event.filteredValue as TimeSummaryListModel[];
    let totalMinutes = TimeHelpers.GetTotalMinutes(filteredRows);
    let totalMinutesRoundUp = TimeHelpers.GetTotalMinutesRounded(filteredRows);
    this.totalHours = TimeHelpers.MinutesToHoursFormat(totalMinutes);
    this.totalHoursRoundUp = TimeHelpers.MinutesToHoursFormat(totalMinutesRoundUp);
  }

  onExportXlsxClick() {
    this.isExportingXlsx = true;
    this._timeSummaryService
      .exportTimeSummaryForMonthXlsx$Response({
        startDate: this.startDate,
        endDate: this.endDate
      })
      .subscribe({
        next: (response) => {
          this.isExportingXlsx = false;
          const fileName = FileDownloadHelpers.fileNameFromContentDisposition(
            response.headers.get('content-disposition'),
            `time-summary-${this.startDate}_to_${this.endDate}.xlsx`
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
