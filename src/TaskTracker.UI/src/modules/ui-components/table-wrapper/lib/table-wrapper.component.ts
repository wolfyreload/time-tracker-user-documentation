import {
  ChangeDetectionStrategy,
  ChangeDetectorRef,
  Component,
  EventEmitter,
  Input,
  OnInit,
  Output,
  ViewChild
} from '@angular/core';
import { Table } from 'primeng/table';
import { ITable } from './interfaces/ITable';
import { ITableRowAction } from './interfaces/ITableRowAction';
import { ITableColumn } from './interfaces/ITableColumn';
import { ITableRowButton } from './interfaces/ITableRowButton';
import { ITableSelection } from './interfaces/ITableSelection';
import { ITableActionButton } from './interfaces/ITableActionButton';
import { ITableAction } from './interfaces/ITableAction';
import { FilterMetadata } from 'primeng/api';

@Component({
  selector: 'ui-table-wrapper',
  templateUrl: './table-wrapper.component.html',
  styleUrls: ['./table-wrapper.component.css'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class TableWrapperComponent<T> implements OnInit, ITableSelection<T> {
  @Input() tableInfo!: ITable<T>;
  @Input() dataRows!: T[];
  @Input() selectedDataRows: T[] | undefined;

  @Output() onRowActionClicked = new EventEmitter<ITableRowAction<T>>();
  @Output() onActionClicked = new EventEmitter<ITableAction>();
  @ViewChild(Table) table!: Table;

  tableRowActions: ITableRowButton[] = [];
  tableActionsButtons: ITableActionButton[] = [];
  globalSearchFields: string[] = [];
  globalFilterString: string = '';

  booleanFilters = [
    { id: undefined, name: 'All' },
    { id: true, name: 'True' },
    { id: false, name: 'False' }
  ];

  selectedColumns: string[] = [];
  columns: ITableColumn[] = [];

  constructor(private _changeDetector: ChangeDetectorRef) {}

  ngOnInit() {
    this.tableInfo.enableSelectable = this.tableInfo.enableSelectable ?? false;
    this.tableInfo.enableSelectAll = this.tableInfo.enableSelectAll ?? false;
    this.tableInfo.enableSorting = this.tableInfo.enableSorting ?? true;
    this.tableInfo.enablePaging = this.tableInfo.enablePaging ?? true;
    this.tableInfo.enableExport = this.tableInfo.enableExport ?? false;
    this.tableInfo.enableFilterRow = this.tableInfo.enableFilterRow ?? false;
    this.tableInfo.enableHeadingFilters = this.tableInfo.enableHeadingFilters ?? true;
    this.tableInfo.enableGlobalFilter = this.tableInfo.enableGlobalFilter ?? true;
    this.tableInfo.enableClearFilter = this.tableInfo.enableClearFilter ?? true;
    this.tableInfo.enableColumnSelector = this.tableInfo.enableColumnSelector ?? false;
    this.tableInfo.rowsPerPage = this.tableInfo.rowsPerPage ?? 10;
    this.tableInfo.rowsPerPageOptions = this.tableInfo.rowsPerPageOptions ?? [10, 25, 50];

    this.columns = this.tableInfo.columnList;
    for (let column of this.columns) {
      column.isVisible = column.isVisible ?? true;
    }
    this.selectedColumns = this.columns.filter((c) => c.isVisible).map((c) => c.field);

    this.tableInfo.rowButtonList = this.tableInfo.rowButtonList ?? [];
    for (let action of this.tableInfo.rowButtonList) {
      action.title = action.title ?? action.name;
    }
    this.tableRowActions = this.tableInfo.rowButtonList;

    this.tableInfo.tableActionButtonList = this.tableInfo.tableActionButtonList ?? [];
    for (let tableActionButton of this.tableInfo.tableActionButtonList) {
      tableActionButton.title = tableActionButton.title ?? tableActionButton.name;
    }
    this.tableActionsButtons = this.tableInfo.tableActionButtonList;
  }

  ngAfterViewInit() {
    if (!this.table.filters['global']) {
      return;
    }

    // On swtiching screens the currently selected global filter is not loading
    // We we retrieve it from state
    this.globalFilterString = (this.table.filters['global'] as FilterMetadata).value;

    // This get's rid of the following error
    // NG0100: ExpressionChangedAfterItHasBeenCheckedError: Expression has changed after it was checked. Previous value: 'x'. Current value: 't'
    this._changeDetector.detectChanges();
  }

  onVisibleColumnsChange() {
    for (let column of this.columns) {
      let matchedColumn = this.selectedColumns.find((s) => s === column.field) !== undefined;
      column.isVisible = matchedColumn;
    }
  }

  actionButtonClickHandler(button: ITableActionButton, event: Event) {
    let tableAction: ITableAction = {
      action: button,
      event: event
    };
    this.onActionClicked.emit(tableAction);
  }

  onActionClick(action: ITableRowButton, model: T, event: Event) {
    let tableRowAction: ITableRowAction<T> = {
      action: action,
      rowData: model,
      event: event
    };
    this.onRowActionClicked.emit(tableRowAction);
  }

  checkPropertyType(fieldName: string, typeToCheck: string) {
    if (this.dataRows === undefined) return false;
    if (this.dataRows.length === 0) return false;

    let type = typeof (this.dataRows as any)[0][fieldName];
    if (type === typeToCheck) {
      return true;
    } else {
      return false;
    }
  }

  private deleteAndRenameColumns() {
    // Clone the model (deep clone)
    let modelClone = JSON.parse(JSON.stringify(this.dataRows));

    let availableColumns = Object.keys(modelClone[0]);

    // Find out which columns to remove
    let columnsToDelete = [];
    for (let availableColumn of availableColumns) {
      let matchingColumn = this.columns.find((a) => a.field === availableColumn && a.isVisible);
      if (matchingColumn === undefined) {
        columnsToDelete.push(availableColumn);
      }
    }

    for (let modelRow of modelClone) {
      // Delete all extra rows
      for (let columnToDelete of columnsToDelete) {
        delete modelRow[columnToDelete];
      }

      // Rename json headings of remaining rows
      for (let column of this.columns) {
        // Skip columns that are not selected
        if (this.selectedColumns.find((f) => f === column.field) === undefined) {
          continue;
        }

        // Rename the column and remove the old column name (if they the field and header name differ)
        if (column.header !== column.field) {
          modelRow[column.header!] = modelRow[column.field];
          delete modelRow[column.field];
        }
      }
    }

    return modelClone;
  }

  SetFilter(value: string, field: string, matchMode: string = 'contains') {
    // Programattically filter the table
    this.table.filter(value, field, matchMode);

    // Fill in the text of the filter column
    this.columns.filter((f) => f.field === field)[0].initialValue = value;
  }

  limitCharacters(value: string, numberofCharacters: number) {
    numberofCharacters = numberofCharacters - 3;

    if (value === undefined || value === null) return value;

    if (value.length > numberofCharacters) {
      value = value.substr(0, numberofCharacters) + '...';
    }

    return value;
  }

  ForceRefresh() {
    // Set a garbage global filter to force the table refresh
    this.table.filterGlobal(null, null);
  }

  GetFilteredRows(): T[] {
    let items: T[] = [];
    if (this.table.filteredValue !== undefined && this.table.filteredValue !== null) {
      this.table.filteredValue.forEach((f) => items.push(f));
    } else {
      this.dataRows.forEach((f) => items.push(f));
    }
    return items;
  }

  public GetSelected(): T[] {
    if (!this.selectedDataRows) return [];
    return this.selectedDataRows;
  }

  public GetUnSelected(): T[] {
    let unselected: T[] = [];
    if (this.selectedDataRows === undefined) return unselected;
    for (let row of this.dataRows) {
      let index = this.selectedDataRows.indexOf(row);
      if (index === -1) {
        unselected.push(row);
      }
    }
    return unselected;
  }

  public ClearSelected() {
    if (this.selectedDataRows) {
      this.selectedDataRows = [];
    }
  }

  clearFilters(primeTable: Table) {
    primeTable.clear();
    this.globalFilterString = '';
  }

  globalFilterTable(dt: Table, event: Event) {
    dt.filterGlobal((event.target as HTMLInputElement).value, 'contains');
  }

  filterTableColumn(dt: Table, event: Event, field: string) {
    dt.filter((event.target as HTMLInputElement).value, field, 'contains');
  }
}
