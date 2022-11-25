import { IButton } from './IButton';

export interface IButtonAction<T> {
  formData: T;
  action: IButton;
  formValid: boolean;
  formErrors?: string[];
  event: Event;
}
