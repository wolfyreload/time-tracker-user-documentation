import { Component, Inject, LOCALE_ID, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { TimeExporterService } from '../../../modules/client-api/services/time-exporter.service';
import { formatDate, NgForOf, NgIf } from '@angular/common';
import { TimeExporterListModel } from '../../../modules/client-api/models/time-exporter-list-model';
import { ToolbarModule } from 'primeng/toolbar';
import { CalendarModule } from 'primeng/calendar';
import { FormsModule } from '@angular/forms';
import { CardModule } from 'primeng/card';
import { TableModule } from 'primeng/table';
import { CaptureTimeBulkService } from '../../../modules/client-api/services/capture-time-bulk.service';
import { TimeCaptureBulkDeleteModel } from '../../../modules/client-api/models/time-capture-bulk-delete-model';
import { ConfirmPopupModule } from 'primeng/confirmpopup';
import { ConfirmationService } from 'primeng/api';
import { BulkCaptureTimeComponent } from '../../components/bulk-capture-time/bulk-capture-time.component';
import { TimeCaptureBulkItemModel } from '../../../modules/client-api/models/time-capture-bulk-item-model';

@Component({
  selector: 'app-export-time-page',
  templateUrl: './export-time-page.component.html',
  styleUrls: ['./export-time-page.component.css'],
  imports: [
    ToolbarModule,
    CalendarModule,
    FormsModule,
    CardModule,
    TableModule,
    NgForOf,
    ConfirmPopupModule,
    BulkCaptureTimeComponent,
    NgIf
  ],
  standalone: true
})
export class ExportTimePageComponent implements OnInit {
  items!: TimeExporterListModel[];

  cols!: any[];
  selectedDate: string;
  totalHours!: string;
  bulkUpdateData: TimeCaptureBulkItemModel | undefined;

  constructor(
    @Inject(LOCALE_ID) private locale: string,
    private _timeExporterService: TimeExporterService,
    private _captureTimeBulkService: CaptureTimeBulkService,
    private _activatedRoute: ActivatedRoute,
    private _router: Router,
    private _confirmationService: ConfirmationService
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
      { field: 'timeTakenInHoursFormat', header: 'Time Taken' }
    ];
    this.refreshTasks();
  }

  private refreshTasks() {
    this.refreshList();
  }

  private refreshList() {
    this._timeExporterService.GetTimeExportItem(this.selectedDate).subscribe((exportData) => {
      this.items = exportData.itemList!;
      this.totalHours = exportData.totalHours as string;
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

  ngOnInit(): void {}

  backEventHandler() {
    this._router.navigateByUrl('/capture/' + this.selectedDate);
  }

  onRowEdit(timeItem: TimeExporterListModel) {
    this.bulkUpdateData = timeItem;
  }

  onRowDelete(event: Event, timeItem: TimeExporterListModel) {
    this._confirmationService.confirm({
      target: event.target!,
      message: 'Are you sure that you want to delete this entry?',
      icon: 'pi pi-exclamation-triangle',
      accept: () => {
        let model: TimeCaptureBulkDeleteModel = timeItem as any;
        model.date = this.selectedDate;
        this._captureTimeBulkService.BulkDeleteTimeCapture(model).subscribe(() => {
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
}
