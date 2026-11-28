import { Component, Input, OnChanges, SimpleChanges, ChangeDetectionStrategy } from '@angular/core';
import { CaptureViewListModel } from '../../../modules/client-api/models/capture-view-list-model';
import { ButtonModule } from '@openng/optimus-ui/button';
import { NgForOf, NgIf } from '@angular/common';
import { SharedModule } from '@openng/optimus-ui/api';
import { TableModule } from '@openng/optimus-ui/table';
import { CaptureTaskPreviewComponent } from '../capture-task-preview/capture-task-preview.component';

@Component({
  selector: 'app-task-item-list',
  templateUrl: './task-item-list.component.html',
  styleUrls: ['./task-item-list.component.css'],
  changeDetection: ChangeDetectionStrategy.Eager,
  imports: [ButtonModule, NgForOf, SharedModule, TableModule, NgIf, CaptureTaskPreviewComponent]
})
export class TaskItemListComponent implements OnChanges {
  @Input() items: any[] = [];
  columns: { field: string; header: string; showFilter: boolean }[];
  hoverTask: CaptureViewListModel | undefined;

  constructor() {
    this.columns = [
      { field: 'startTime', header: 'Started', showFilter: false },
      { field: 'endTime', header: 'Ended', showFilter: false },
      { field: 'length', header: 'Minutes', showFilter: false },
      { field: 'windowName', header: 'Window Name', showFilter: true },
      { field: 'applicationName', header: 'Application Name', showFilter: true },
      { field: 'clientName', header: 'Client', showFilter: true },
      { field: 'projectName', header: 'Project', showFilter: true },
      { field: 'activityName', header: 'Activity', showFilter: true }
    ];
  }

  ngOnChanges(changes: SimpleChanges): void {
    for (let item of this.items) {
      item.length = this.calculateDifferenceInMinutes(item.startTime, item.endTime);
      item.startTime = item.startTime.slice(11, 16);
      item.endTime = item.endTime.slice(11, 16);
    }
  }

  private calculateDifferenceInMinutes(startTime: string, endTime: string) {
    const date1 = new Date(startTime);
    const date2 = new Date(endTime);
    const differenceInMilliseconds = date2.getTime() - date1.getTime();
    const differenceInMinutes = differenceInMilliseconds / 1000 / 60;
    return differenceInMinutes;
  }

  onMouseEnterTaskHandler(rowData: any) {
    this.hoverTask = rowData;
  }

  onMouseLeaveTaskHandler() {
    this.hoverTask = undefined;
  }
}
