import { ITableActionButton } from './ITableActionButton';

export interface ITableAction {
  action: ITableActionButton;
  event?: Event;
}
