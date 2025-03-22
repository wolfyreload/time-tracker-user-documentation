import {
  ChangeDetectionStrategy,
  Component,
  EventEmitter,
  Input,
  OnInit,
  Output
} from '@angular/core';
import { IButton } from './interfaces/IButton';
import { IButtonAction } from './interfaces/IButtonAction';
import { IControlType } from './interfaces/IControlType';
import { IDropDownAction } from './interfaces/IDropDownAction';
import { IForm } from './interfaces/IForm';
import { IFormField } from './interfaces/IFormField';

@Component({
    selector: 'ui-form-wrapper',
    templateUrl: './form-wrapper.component.html',
    styleUrls: ['./form-wrapper.component.css'],
    changeDetection: ChangeDetectionStrategy.OnPush,
    standalone: false
})
export class FormWrapperComponent<T> implements OnInit {
  @Input() formInfo!: IForm<T>;
  @Input() formData!: T | any;

  @Output() onFormActionClicked = new EventEmitter<IButtonAction<T>>();
  @Output() onDropdownActionEvent = new EventEmitter<IDropDownAction>();

  showDialog: boolean = true;
  fieldList: IFormField[] = [];
  buttonList: IButton[] = [];

  ngOnInit() {
    this.fieldList = this.formInfo.fieldList ?? [];
    this.buttonList = this.formInfo.buttonList ?? [];

    if (this.formData === undefined) {
      this.formData = {} as T;
    }

    for (let field of this.fieldList) {
      field.name = field.name ?? field.title;
      field.controlType = field.controlType ?? IControlType.textbox;
      field.fieldType = field.fieldType ?? 'text';
      field.controlSize = field.controlSize ?? 6;
      field.disabled = field.disabled ?? false;
      field.required = field.required ?? false;
      field.maxlength = field.maxlength ?? 999999;

      // if field is disabled, it cannot be required
      if (field.disabled) {
        field.required = false;
      }
    }

    for (let button of this.buttonList) {
      button.title = button.title ?? button.name;
    }
  }

  onDropDownChangeHandler(field: IFormField, event: any) {
    const dropDownActionParams: IDropDownAction = {
      field: field,
      value: event.name
    };
    this.onDropdownActionEvent.emit(dropDownActionParams);
  }

  buttonClickHandler(button: IButton, event: Event) {
    let formErrors = [];
    let formData = this.formData;
    for (let field of this.fieldList) {
      if (
        field.required &&
        (formData[field.name] === undefined ||
          formData[field.name] === null ||
          formData[field.name] === '')
      ) {
        formErrors.push('"' + field.title + '" field required');
      }
    }
    let formValid = formErrors.length === 0;

    const buttonEventParams: IButtonAction<T> = {
      formData: this.formData,
      action: button,
      formErrors: formErrors,
      formValid: formValid,
      event: event
    };
    this.onFormActionClicked.emit(buttonEventParams);
  }
}
