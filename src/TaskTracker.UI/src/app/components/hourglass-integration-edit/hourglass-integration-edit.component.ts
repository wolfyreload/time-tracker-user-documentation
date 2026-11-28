import { Component, EventEmitter, OnInit, Output, ChangeDetectionStrategy } from '@angular/core';
import { DialogModule } from '@openng/optimus-ui/dialog';
import { ReactiveFormsModule } from '@angular/forms';
import { FormWrapperModule, IButtonAction, IControlType, IForm } from '@ui-components/form-wrapper';
import { NgIf } from '@angular/common';
import { HourglassIntegrationEditModel } from '../../../modules/client-api/models/hourglass-integration-edit-model';
import { ButtonModule } from '@openng/optimus-ui/button';
import { MessageServiceWrapper } from '../../services/message-service-wrapper.service';
import { HourglassIntegrationService } from 'src/modules/client-api/services';

@Component({
  selector: 'app-hourglass-integration-edit',
  templateUrl: './hourglass-integration-edit.component.html',
  styleUrls: ['./hourglass-integration-edit.component.css'],
  changeDetection: ChangeDetectionStrategy.Eager,
  imports: [DialogModule, ReactiveFormsModule, FormWrapperModule, NgIf, ButtonModule]
})
export class HourglassIntegrationEditComponent implements OnInit {
  @Output() onClosedEvent = new EventEmitter<void>();
  showDialog: boolean = true;
  isTestingApiKey: boolean = false;
  isImportingData: boolean = false;

  formInfo: IForm<HourglassIntegrationEditModel> = {
    fieldList: [
      {
        name: 'enableIntegration',
        title: 'Enable Integration',
        controlType: IControlType.switch,
        controlSize: 12
      },
      {
        name: 'hourglassUrl',
        title: 'Hourglass URL',
        fieldType: 'text',
        controlSize: 12
      },
      {
        name: 'hourglassApiKey',
        title: 'Hourglass API Key',
        fieldType: 'password',
        controlSize: 12
      }
    ],
    buttonList: [{ name: 'Save' }]
  };
  formData: HourglassIntegrationEditModel | undefined;

  constructor(
    private _hourglassIntegrationService: HourglassIntegrationService,
    private _messageServiceWrapper: MessageServiceWrapper
  ) {}

  ngOnInit(): void {
    this._hourglassIntegrationService.getHourglassIntegrationSettings().subscribe((settings) => {
      this.formData = settings;
    });
  }

  onHideHandler() {
    this.onClosedEvent.emit();
  }

  onFormActionClickedHandler(event: IButtonAction<HourglassIntegrationEditModel>) {
    let model = event.formData;
    this._hourglassIntegrationService
      .updateHourglassIntegrationSettings({ body: model })
      .subscribe(() => {
        this._messageServiceWrapper.AddSuccessMessage(
          'Hourglass integration settings saved successfully'
        );
        this.onClosedEvent.emit();
      });
  }

  onTestApiKeyClick() {
    if (!this.formData) return;

    if (!this.formData.hourglassUrl || !this.formData.hourglassApiKey) {
      this._messageServiceWrapper.AddWarningMessage(
        'Please enter both URL and API Key before testing'
      );
      return;
    }

    this.isTestingApiKey = true;
    this._hourglassIntegrationService.testHourglassApiKey({ body: this.formData }).subscribe({
      next: (result) => {
        this.isTestingApiKey = false;
        if (result.isSuccess) {
          this._messageServiceWrapper.AddSuccessMessage(result.message ?? '');
        } else {
          this._messageServiceWrapper.AddErrorMessage(result.message ?? '');
        }
      },
      error: (error) => {
        this.isTestingApiKey = false;
        this._messageServiceWrapper.AddErrorMessage('Failed to test API key: ' + error.message);
      }
    });
  }

  onImportProjectDataClick() {
    if (!this.formData) return;

    if (!this.formData.enableIntegration) {
      this._messageServiceWrapper.AddWarningMessage('Please enable Hourglass integration first');
      return;
    }

    if (!this.formData.hourglassUrl || !this.formData.hourglassApiKey) {
      this._messageServiceWrapper.AddWarningMessage(
        'Please configure URL and API Key before importing'
      );
      return;
    }

    this.isImportingData = true;
    this._hourglassIntegrationService.importHourglassProjectData().subscribe({
      next: (result) => {
        this.isImportingData = false;
        if (result.isSuccess) {
          this._messageServiceWrapper.AddSuccessMessage(result.message ?? '');
        } else {
          this._messageServiceWrapper.AddErrorMessage(result.message ?? '');
        }
      },
      error: (error) => {
        this.isImportingData = false;
        this._messageServiceWrapper.AddErrorMessage(
          'Failed to import project data: ' + error.message
        );
      }
    });
  }
}
