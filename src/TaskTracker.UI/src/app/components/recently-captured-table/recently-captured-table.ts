import {
  ChangeDetectorRef,
  Component,
  EventEmitter,
  OnInit,
  Output,
  ChangeDetectionStrategy
} from '@angular/core';
import { ITable, ITableRowAction, TableWrapperModule } from '@ui-components/table-wrapper';
import { RecentlyCapturedListModel } from 'src/modules/client-api/models';
import { CaptureTimeService } from 'src/modules/client-api/services';

@Component({
  selector: 'app-recently-captured-table',
  templateUrl: './recently-captured-table.html',
  styleUrls: ['./recently-captured-table.css'],
  changeDetection: ChangeDetectionStrategy.Eager,
  imports: [TableWrapperModule]
})
export class RecentlyCapturedTableComponent implements OnInit {
  @Output() onRecentlyCapturedClicked = new EventEmitter<
    ITableRowAction<RecentlyCapturedListModel>
  >();

  tableInfo: ITable<RecentlyCapturedListModel> = {
    columnList: [
      { name: 'clientName', title: 'Client Name', maxCharacters: 20 },
      { name: 'projectName', title: 'Project Name', maxCharacters: 20 },
      { name: 'activityName', title: 'Activity Name', maxCharacters: 20 },
      { name: 'ticketNumber', title: 'Ticket Number', maxCharacters: 20 },
      { name: 'taskDescription', title: 'Description', maxCharacters: 20 }
    ],
    rowButtonList: [{ name: 'Select', title: 'Select' }],
    enableFilterRow: false,
    enablePaging: true,
    enableClearFilter: false,
    enableGlobalFilter: true,
    enableHeadingFilters: false,
    enableSorting: false
  };
  tableData!: RecentlyCapturedListModel[];

  constructor(
    private _service: CaptureTimeService,
    private _cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this._service.getRecentlyCapturedList().subscribe((results) => {
      this.tableData = results;
      this._cdr.detectChanges();
    });
  }

  onTableRowActionClickedHandler(event: ITableRowAction<RecentlyCapturedListModel>) {
    this.onRecentlyCapturedClicked.emit(event);
  }
}
