import { ITableRowButton } from './ITableRowButton';

export interface ITableRowAction<T> {
  action: ITableRowButton;
  rowData: T;
  event?: Event;
}
