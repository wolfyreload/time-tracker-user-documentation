import { Component, EventEmitter, OnInit, Output } from '@angular/core';
import { DialogModule } from 'primeng/dialog';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { GlobalConfigurationService } from '../../../modules/client-api/services/global-configuration.service';
import { InputTextModule } from 'primeng/inputtext';
import { ToolbarModule } from 'primeng/toolbar';
import { ButtonModule } from 'primeng/button';
import { GlobalConfigurationEditModel } from '../../../modules/client-api/models/global-configuration-edit-model';
import { FormWrapperModule, IButtonAction, IControlType, IForm } from '@ui-components/form-wrapper';
import { NgIf } from '@angular/common';

@Component({
  selector: 'app-global-configuration-edit',
  templateUrl: './global-configuration-edit.component.html',
  styleUrls: ['./global-configuration-edit.component.css'],
  imports: [
    DialogModule,
    ReactiveFormsModule,
    InputTextModule,
    ToolbarModule,
    ButtonModule,
    FormWrapperModule,
    NgIf
  ],
  standalone: true
})
export class GlobalConfigurationEditComponent implements OnInit {
  @Output() onClosedEvent = new EventEmitter<void>();
  showDialog: boolean = true;

  form: IForm<GlobalConfigurationEditModel> = {
    formName: 'global-form-edit',
    fieldList: [
      {
        name: 'screenPollIntervalInMinutes',
        title: 'Screen Poll Interval (In Minutes)',
        fieldType: 'number'
      },
      {
        name: 'idleTimeThresholdMinutes',
        title: 'Idle Time Threshold (In Minutes)',
        fieldType: 'number'
      },
      {
        name: 'noActivityThresholdInMinutes',
        title: 'No Activity Threshold (In Minutes)',
        fieldType: 'number'
      },
      {
        name: 'isAutoStartEnabled',
        title: 'Auto Start Application',
        controlType: IControlType.switch
      }
    ],
    buttonList: [{ name: 'Save' }]
  };
  formData: GlobalConfigurationEditModel | undefined;

  constructor(private _globalConfigurationService: GlobalConfigurationService) {}

  ngOnInit(): void {
    this._globalConfigurationService.GetGlobalConfigurationSettings().subscribe((settings) => {
      this.formData = settings;
    });
  }

  onHideHandler() {
    this.onClosedEvent.emit();
  }

  onSaveClickHandler(event: IButtonAction<GlobalConfigurationEditModel>) {
    let model = event.data;
    this._globalConfigurationService.UpdateGlobalConfigurationSettings(model).subscribe(() => {
      this.onClosedEvent.emit();
    });
  }
}
