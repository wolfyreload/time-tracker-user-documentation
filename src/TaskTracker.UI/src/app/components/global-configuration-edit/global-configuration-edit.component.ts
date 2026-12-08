import { Component, EventEmitter, OnInit, Output, ChangeDetectionStrategy } from '@angular/core';
import { DialogModule } from '@openng/optimus-ui/dialog';
import { ReactiveFormsModule } from '@angular/forms';
import { GlobalConfigurationService } from '../../../modules/client-api/services/global-configuration.service';
import { InputTextModule } from '@openng/optimus-ui/inputtext';
import { ToolbarModule } from '@openng/optimus-ui/toolbar';
import { ButtonModule } from '@openng/optimus-ui/button';
import { GlobalConfigurationEditModel } from '../../../modules/client-api/models/global-configuration-edit-model';
import { FormWrapperModule, IButtonAction, IControlType, IForm } from '@ui-components/form-wrapper';
import { NgIf } from '@angular/common';
import { MessageServiceWrapper } from '../../services/message-service-wrapper.service';
import { ThemeService } from '../../services/theme.service';

@Component({
  selector: 'app-global-configuration-edit',
  templateUrl: './global-configuration-edit.component.html',
  styleUrls: ['./global-configuration-edit.component.css'],
  changeDetection: ChangeDetectionStrategy.Eager,
  imports: [
    DialogModule,
    ReactiveFormsModule,
    InputTextModule,
    ToolbarModule,
    ButtonModule,
    FormWrapperModule,
    NgIf
  ]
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
      },
      {
        name: 'theme',
        title: 'Theme',
        controlType: IControlType.dropdown,
        lookupData: [{ name: 'System' }, { name: 'Light' }, { name: 'Dark' }]
      }
    ],
    buttonList: [{ name: 'Save' }]
  };
  formData: GlobalConfigurationEditModel | undefined;

  constructor(
    private _globalConfigurationService: GlobalConfigurationService,
    private _messageServiceWrapper: MessageServiceWrapper,
    private _themeService: ThemeService
  ) {}

  ngOnInit(): void {
    this._globalConfigurationService.getGlobalConfigurationSettings().subscribe((settings) => {
      this.formData = {
        ...settings,
        theme: this._themeService.normalizeTheme(settings.theme)
      };
    });
  }

  onHideHandler() {
    this.onClosedEvent.emit();
  }

  onFormActionClickedHandler(event: IButtonAction<GlobalConfigurationEditModel>) {
    let model = {
      ...event.formData,
      theme: this._themeService.normalizeTheme(event.formData.theme)
    };
    this._globalConfigurationService.updateGlobalConfigurationSettings({ body: model }).subscribe({
      next: () => {
        this._themeService.applyTheme(model.theme);
        this._messageServiceWrapper.AddSuccessMessage('Global settings saved successfully');
        this.onClosedEvent.emit();
      },
      error: (error) => {
        this._messageServiceWrapper.AddErrorMessage(
          'Failed to save global settings: ' + error.message
        );
      }
    });
  }
}
