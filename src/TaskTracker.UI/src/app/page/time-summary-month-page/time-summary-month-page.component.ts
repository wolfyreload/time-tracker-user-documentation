import { Component, Inject, LOCALE_ID, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { formatDate, NgForOf, NgIf } from '@angular/common';
import { ToolbarModule } from 'primeng/toolbar';
import { CalendarModule } from 'primeng/calendar';
import { FormsModule } from '@angular/forms';
import { CardModule } from 'primeng/card';
import { TableModule } from 'primeng/table';
import { CaptureTimeBulkService } from '../../../modules/client-api/services/capture-time-bulk.service';
import { TimeSummaryService } from '../../../modules/client-api/services/time-summary.service';
import { TimeSummaryListModel } from '../../../modules/client-api/models/time-summary-list-model';
import { TimeHelpers } from '../../../helpers/time-helpers';

@Component({
  selector: 'app-time-summary-month-page',
  templateUrl: './time-summary-month-page.component.html',
  styleUrls: ['./time-summary-month-page.component.css'],
  imports: [ToolbarModule, CalendarModule, FormsModule, CardModule, TableModule, NgForOf, NgIf],
  standalone: true
})
export class TimeSummaryMonthPageComponent implements OnInit {
  items!: TimeSummaryListModel[];

  cols!: any[];
  startDate: string;
  endDate: string;
  totalHours!: string;
  totalHoursRoundUp!: string;

  constructor(
    @Inject(LOCALE_ID) private locale: string,
    private _timeSummaryService: TimeSummaryService,
    private _captureTimeBulkService: CaptureTimeBulkService,
    private _activatedRoute: ActivatedRoute,
    private _router: Router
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
    this.refreshTasks();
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
    let params: TimeSummaryService.GetTimeSummaryForMonthParams = {
      startDate: this.startDate,
      endDate: this.endDate
    };
    this._timeSummaryService.GetTimeSummaryForMonth(params).subscribe((exportData) => {
      if (exportData.itemList === undefined) return;
      let totalMinutes = TimeHelpers.GetTotalMinutes(exportData.itemList);
      let totalMinutesRoundUp = TimeHelpers.GetTotalMinutesRounded(exportData.itemList);
      this.totalHours = TimeHelpers.MinutesToHoursFormat(totalMinutes);
      this.totalHoursRoundUp = TimeHelpers.MinutesToHoursFormat(totalMinutesRoundUp);
      this.items = exportData.itemList;
    });
  }

  calendarChangeEventHandler() {
    this.refreshTasks();
  }

  ngOnInit(): void {}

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
}
