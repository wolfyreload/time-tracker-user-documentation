import { Component, EventEmitter, OnInit, Output, ChangeDetectionStrategy } from '@angular/core';
import { DialogModule } from '@openng/optimus-ui/dialog';
import { ReactiveFormsModule } from '@angular/forms';
import { RetentionSettingsService } from 'src/modules/client-api/services';
import { FormWrapperModule, IButtonAction, IControlType, IForm } from '@ui-components/form-wrapper';
import { NgIf } from '@angular/common';
import { RetentionSettingsEditModel } from '../../../modules/client-api/models/retention-settings-edit-model';
import { MessageServiceWrapper } from '../../services/message-service-wrapper.service';

@Component({
  selector: 'app-retention-settings-edit',
  templateUrl: './retention-settings-edit.component.html',
  changeDetection: ChangeDetectionStrategy.Eager,
  imports: [DialogModule, ReactiveFormsModule, FormWrapperModule, NgIf]
})
export class RetentionSettingsEditComponent implements OnInit {
  @Output() onClosedEvent = new EventEmitter<void>();
  showDialog: boolean = true;

  formInfo: IForm<RetentionSettingsEditModel> = {
    fieldList: [
      {
        name: 'deleteTimeEntries',
        title: 'Delete Time Entries',
        controlType: IControlType.switch
      },
      {
        name: 'deleteScreenshots',
        title: 'Delete Screenshots',
        controlType: IControlType.switch
      },
      {
        name: 'databaseRetentionDays',
        title: 'Database Retention (Days)',
        fieldType: 'number'
      },
      {
        name: 'screenshotRetentionDays',
        title: 'Screenshot Retention (Days)',
        fieldType: 'number'
      }
    ],
    buttonList: [{ name: 'Save' }]
  };
  formData: RetentionSettingsEditModel | undefined;

  constructor(
    private _retensionSettingsService: RetentionSettingsService,
    private _messageServiceWrapper: MessageServiceWrapper
  ) {}

  ngOnInit(): void {
    this._retensionSettingsService.getRetentionSettings().subscribe((settings) => {
      this.formData = settings;
    });
  }

  onHideHandler() {
    this.onClosedEvent.emit();
  }

  onFormActionClickedHandler(event: IButtonAction<RetentionSettingsEditModel>) {
    this._retensionSettingsService.updateRetentionSettings({ body: event.formData }).subscribe({
      next: () => {
        this._messageServiceWrapper.AddSuccessMessage('Retention settings saved successfully');
        this.onClosedEvent.emit();
      },
      error: (error) => {
        this._messageServiceWrapper.AddErrorMessage(
          'Failed to save retention settings: ' + error.message
        );
      }
    });
  }
}
