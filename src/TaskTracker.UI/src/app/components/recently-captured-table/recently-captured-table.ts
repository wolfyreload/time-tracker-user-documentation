import { Component, EventEmitter, OnInit, Output } from '@angular/core';
import { ITable, ITableRowAction, TableWrapperModule } from '@ui-components/table-wrapper';
import { RecentlyCapturedListModel } from 'src/modules/client-api/models';
import { CaptureTimeService } from 'src/modules/client-api/services';

@Component({
  selector: 'app-recently-captured-table',
  templateUrl: './recently-captured-table.html',
  standalone: true,
  imports: [TableWrapperModule]
})
export class RecentlyCapturedTableComponent implements OnInit {
  @Output() onRecentlyCapturedClicked = new EventEmitter<
    ITableRowAction<RecentlyCapturedListModel>
  >();

  tableInfo: ITable<RecentlyCapturedListModel> = {
    stateKey: 'recently-captured-table',
    columnList: [
      { name: 'clientName', title: 'Client Name', maxCharacters: 17 },
      { name: 'projectName', title: 'Project Name', maxCharacters: 17 },
      { name: 'activityName', title: 'Activity Name', maxCharacters: 17 },
      { name: 'ticketNumber', title: 'Ticket Number', maxCharacters: 20 },
      { name: 'taskDescription', title: 'Description', maxCharacters: 17 }
    ],
    rowButtonList: [{ name: 'Select', title: 'Select' }],
    enableFilterRow: false,
    enablePaging: false,
    enableClearFilter: false,
    enableGlobalFilter: false,
    enableHeadingFilters: false,
    enableSorting: false
  };
  tableData!: RecentlyCapturedListModel[];

  constructor(private _service: CaptureTimeService) {}

  ngOnInit(): void {
    this._service.GetRecentlyCapturedList().subscribe((results) => {
      this.tableData = results;
    });
  }

  onTableRowActionClickedHandler(event: ITableRowAction<RecentlyCapturedListModel>) {
    this.onRecentlyCapturedClicked.emit(event);
  }
}
