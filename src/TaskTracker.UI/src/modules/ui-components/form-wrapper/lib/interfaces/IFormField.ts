import { LookupModel } from '../models/lookup-model';
import { IControlType } from './IControlType';
import { ILookupInfo } from './ILookupInfo';

export interface IFormField {
  /* the mapped name of the field, should be the same as the provided model */
  name: string;
  /* the name of the field displayed in the UI */
  title?: string;
  /* disables the field (we don't actually disable the control but rather just mark it as readonly, so we can still copy data out of the control) */
  disabled?: boolean;
  /* highlights if the field is required or not, default false */
  required?: boolean;
  /* options are textbox, dropdown and switch */
  controlType?: IControlType;
  /* the bootstrap control size valid numbers are 1-12 */
  controlSize?: number;
  /* input type, valid options are text, number, password */
  fieldType?: 'text' | 'number' | 'password';
  /* lookup information used for drop down lists */
  lookupData?: LookupModel[];
  /* the maximum number of characters that can be entered into a field, default 999,999 */
  maxlength?: number;
}
