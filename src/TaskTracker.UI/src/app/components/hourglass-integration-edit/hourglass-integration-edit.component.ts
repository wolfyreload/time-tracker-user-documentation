import { Component, EventEmitter, OnInit, Output } from '@angular/core';
import { DialogModule } from 'primeng/dialog';
import { ReactiveFormsModule } from '@angular/forms';
import { GlobalConfigurationService } from '../../../modules/client-api/services/global-configuration.service';
import { FormWrapperModule, IButtonAction, IControlType, IForm } from '@ui-components/form-wrapper';
import { NgIf } from '@angular/common';
import { HourglassIntegrationEditModel } from '../../../modules/client-api/models/hourglass-integration-edit-model';
import { ButtonModule } from 'primeng/button';
import { MessageService } from 'primeng/api';
import { ToastModule } from 'primeng/toast';

@Component({
    selector: 'app-hourglass-integration-edit',
    templateUrl: './hourglass-integration-edit.component.html',
    styleUrls: ['./hourglass-integration-edit.component.css'],
    imports: [
        DialogModule,
        ReactiveFormsModule,
        FormWrapperModule,
        NgIf,
        ButtonModule,
        ToastModule
    ],
    providers: [MessageService]
})
export class HourglassIntegrationEditComponent implements OnInit {
  @Output() onClosedEvent = new EventEmitter<void>();
  showDialog: boolean = true;
  isTestingApiKey: boolean = false;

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
    private _globalConfigurationService: GlobalConfigurationService,
    private _messageService: MessageService
  ) {}

  ngOnInit(): void {
    this._globalConfigurationService.GetHourglassIntegrationSettings().subscribe((settings) => {
      this.formData = settings;
    });
  }

  onHideHandler() {
    this.onClosedEvent.emit();
  }

  onFormActionClickedHandler(event: IButtonAction<HourglassIntegrationEditModel>) {
    let model = event.formData;
    this._globalConfigurationService.UpdateHourglassIntegrationSettings(model).subscribe(() => {
      this._messageService.add({
        severity: 'success',
        summary: 'Success',
        detail: 'Hourglass integration settings saved successfully'
      });
      this.onClosedEvent.emit();
    });
  }

  onTestApiKeyClick() {
    if (!this.formData) return;

    if (!this.formData.hourglassUrl || !this.formData.hourglassApiKey) {
      this._messageService.add({
        severity: 'warn',
        summary: 'Warning',
        detail: 'Please enter both URL and API Key before testing'
      });
      return;
    }

    this.isTestingApiKey = true;
    this._globalConfigurationService.TestHourglassApiKey(this.formData).subscribe({
      next: (result) => {
        this.isTestingApiKey = false;
        if (result.isSuccess) {
          this._messageService.add({
            severity: 'success',
            summary: 'Success',
            detail: result.message
          });
        } else {
          this._messageService.add({
            severity: 'error',
            summary: 'Error',
            detail: result.message
          });
        }
      },
      error: (error) => {
        this.isTestingApiKey = false;
        this._messageService.add({
          severity: 'error',
          summary: 'Error',
          detail: 'Failed to test API key: ' + error.message
        });
      }
    });
  }
}
