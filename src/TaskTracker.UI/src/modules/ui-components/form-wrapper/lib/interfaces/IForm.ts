import { IButton } from './IButton';
import { IFormField } from './IFormField';

export interface IForm<T> {
  formName: string;
  fieldList?: IFormField[];
  buttonList?: IButton[];
}
