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

  formInfo: IForm<GlobalConfigurationEditModel> = {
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
      },
      {
        name: 'roundUpMinutes',
        title: 'Round Up Minutes',
        fieldType: 'number'
      },
      {
        name: 'roundByMinutes',
        title: 'Round By Minutes',
        fieldType: 'number'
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

  onFormActionClickedHandler(event: IButtonAction<GlobalConfigurationEditModel>) {
    let model = event.formData;
    this._globalConfigurationService.UpdateGlobalConfigurationSettings(model).subscribe(() => {
      this.onClosedEvent.emit();
    });
  }
}
