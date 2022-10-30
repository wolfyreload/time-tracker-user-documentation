import { Component, Inject, LOCALE_ID, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { TimeExporterService } from '../../../modules/client-api/services/time-exporter.service';
import { formatDate } from '@angular/common';
import { TimeExporterListModel } from '../../../modules/client-api/models/time-exporter-list-model';

@Component({
  selector: 'app-export-time-page',
  templateUrl: './export-time-page.component.html',
  styleUrls: ['./export-time-page.component.css']
})
export class ExportTimePageComponent implements OnInit {
  items!: TimeExporterListModel[];

  cols!: any[];

  constructor(
    @Inject(LOCALE_ID) private locale: string,
    private _timeExporterService: TimeExporterService,
    private _route: ActivatedRoute
  ) {
    let selectedDate = this._route.snapshot.params['date'];
    if (selectedDate === undefined) {
      selectedDate = formatDate(Date.now(), 'yyyy-MM-dd', this.locale);
    }

    this.cols = [
      { field: 'clientName', header: 'Client' },
      { field: 'projectName', header: 'Project' },
      { field: 'activityName', header: 'Activity' },
      { field: 'ticketNumber', header: 'Ticket Number' },
      { field: 'TaskDescription', header: 'Description' },
      { field: 'timeTakenInHoursFormat', header: 'Time' }
    ];

    this._timeExporterService
      .apiTimeExporterGetTimeExportListGet$Json({ date: selectedDate })
      .subscribe((exportData) => {
        this.items = exportData;
      });
  }

  ngOnInit(): void {}
}
