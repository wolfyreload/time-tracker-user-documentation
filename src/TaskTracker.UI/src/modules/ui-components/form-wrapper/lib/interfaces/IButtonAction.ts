import { IButton } from './IButton';

export interface IButtonAction<T> {
  data: T;
  action: IButton;
  formValid: boolean;
  formErrors?: string[];
}
