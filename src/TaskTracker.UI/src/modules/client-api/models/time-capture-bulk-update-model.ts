/* tslint:disable */
import { TimeCaptureBulkItemModel } from './time-capture-bulk-item-model';
export interface TimeCaptureBulkUpdateModel {
  date: string;
  newValues: TimeCaptureBulkItemModel;
  oldValues: TimeCaptureBulkItemModel;
}
