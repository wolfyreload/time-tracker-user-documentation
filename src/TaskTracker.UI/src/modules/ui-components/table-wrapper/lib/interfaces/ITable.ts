import { ITableActionButton as ITableActionButton } from './ITableActionButton';
import { ITableColumn } from './ITableColumn';
import { ITableRowButton } from './ITableRowButton';

export interface ITable<T> {
  columnList: ITableColumn[];
  rowButtonList?: ITableRowButton[];
  tableActionButtonList?: ITableActionButton[];
  /* add select row checkbox, default false */
  enableSelectable?: boolean;
  /* add select all rows oftion, false */
  enableSelectAll?: boolean;
  /* enable column sorting, default true */
  enableSorting?: boolean;
  /* enable table paging, default true */
  enablePaging?: boolean;
  /* enable exporting to xlsx, default false */
  enableExport?: boolean;
  /* enable filter row below each column heading, default false */
  enableFilterRow?: boolean;
  /* enable filter next to column heading, default true */
  enableHeadingFilters?: boolean;
  /* enable global column filter, default true */
  enableGlobalFilter?: boolean;
  /* enable clear filters and sorting button, default true */
  enableClearFilter?: boolean;
  /* enable dynamically showing or hiding columns, default false */
  enableColumnSelector?: boolean;
  /* the starting number of rows in a page, default 10 */
  rowsPerPage?: number;
  /* number of rows per page selection options, default [10, 25, 50] */
  rowsPerPageOptions?: number[];
  /* 
    storage variable to hold table state information, 
    keeps filters and sorting order on page refresh, default null 
    just assign string value to enable. Make sure you use a unique value
    per table in the system
  */
  stateKey?: string;
}
