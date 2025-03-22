import { Component, EventEmitter, OnInit, Output } from '@angular/core';
import { DialogModule } from 'primeng/dialog';
import { ReactiveFormsModule } from '@angular/forms';
import { GlobalConfigurationService } from '../../../modules/client-api/services/global-configuration.service';
import { FormWrapperModule, IButtonAction, IControlType, IForm } from '@ui-components/form-wrapper';
import { NgIf } from '@angular/common';
import { RetentionSettingsEditModel } from '../../../modules/client-api/models/retention-settings-edit-model';

@Component({
    selector: 'app-retention-settings-edit',
    templateUrl: './retention-settings-edit.component.html',
    imports: [
        DialogModule,
        ReactiveFormsModule,
        FormWrapperModule,
        NgIf
    ]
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
      },
    ],
    buttonList: [{ name: 'Save' }]
  };
  formData: RetentionSettingsEditModel | undefined;

  constructor(private _globalConfigurationService: GlobalConfigurationService) {}

  ngOnInit(): void {
    this._globalConfigurationService.GetRetentionSettings().subscribe((settings) => {
      this.formData = settings;
    });
  }

  onHideHandler() {
    this.onClosedEvent.emit();
  }

  onFormActionClickedHandler(event: IButtonAction<RetentionSettingsEditModel>) {
    this._globalConfigurationService.UpdateRetentionSettings(event.formData).subscribe(() => {
      this.onClosedEvent.emit();
    });
  }
}