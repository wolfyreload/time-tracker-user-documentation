import { IButton } from './IButton';
import { IFormField } from './IFormField';

export interface IForm<T> {
  fieldList?: IFormField[];
  buttonList?: IButton[];
}
