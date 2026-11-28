import { Component, EventEmitter, OnInit, Output, ChangeDetectionStrategy } from '@angular/core';
import { DialogModule } from '@openng/optimus-ui/dialog';
import { ReactiveFormsModule } from '@angular/forms';
import { FormWrapperModule, IButtonAction, IControlType, IForm } from '@ui-components/form-wrapper';
import { ExclusionEditModel } from '../../../modules/client-api/models/exclusion-edit-model';
import {
  ITable,
  ITableAction,
  ITableRowAction,
  TableWrapperModule
} from '@ui-components/table-wrapper';
import { ExclusionListModel } from '../../../modules/client-api/models/exclusion-list-model';
import { ExclusionService } from '../../../modules/client-api/services/exclusion.service';
import { NgIf } from '@angular/common';
import { MessageServiceWrapper } from '../../services/message-service-wrapper.service';

@Component({
  selector: 'app-exclusion-edit',
  templateUrl: './exclusion-edit.component.html',
  styleUrls: ['./exclusion-edit.component.css'],
  changeDetection: ChangeDetectionStrategy.Eager,
  imports: [DialogModule, ReactiveFormsModule, FormWrapperModule, TableWrapperModule, NgIf]
})
export class ExclusionEditComponent implements OnInit {
  @Output() onClosedEvent = new EventEmitter<void>();
  showDialog: boolean = true;

  tableInfo: ITable<ExclusionListModel> = {
    stateKey: 'exclusion-edit-table',
    columnList: [
      { name: 'windowNameLike', title: 'Window Name' },
      { name: 'applicationNameLike', title: 'Application Name' },
      { name: 'isHideApplicationName', title: 'Hide Application' },
      { name: 'isHideWindowName', title: 'Hide Window' },
      { name: 'isHideScreenshot', title: 'Hide Screenshot' }
    ],
    rowButtonList: [{ name: 'Edit' }, { name: 'Clone' }, { name: 'Delete' }],
    tableActionButtonList: [{ name: 'Add' }]
  };
  tableData: ExclusionListModel[] | undefined;
  form: IForm<ExclusionEditModel> = {
    fieldList: [
      { name: 'windowNameLike', title: 'Window Name' },
      { name: 'applicationNameLike', title: 'Application Name' },
      {
        name: 'isHideApplicationName',
        title: 'Hide Application',
        controlType: IControlType.switch
      },
      { name: 'isHideWindowName', title: 'Hide Window', controlType: IControlType.switch },
      { name: 'isHideScreenshot', title: 'Hide Screenshot', controlType: IControlType.switch }
    ],
    buttonList: [{ name: 'Back' }, { name: 'Save' }]
  };
  formData: ExclusionEditModel | undefined;

  constructor(
    private _exclusionService: ExclusionService,
    private _messageServiceWrapper: MessageServiceWrapper
  ) {}

  ngOnInit(): void {
    this.refreshList();
  }

  private refreshList() {
    this._exclusionService.getExclusionList().subscribe((list) => {
      this.tableData = list;
    });
  }

  onHideHandler() {
    this.onClosedEvent.emit();
  }

  onTableRowActionClickedHandler(event: ITableRowAction<ExclusionListModel>) {
    switch (event.action.name) {
      case 'Edit':
        this.formData = event.rowData;
        break;
      case 'Clone':
        this.formData = { ...event.rowData, exclusionID: 0 };
        break;
      case 'Delete':
        this._exclusionService
          .deleteExclusion({ exclusionID: event.rowData.exclusionID })
          .subscribe(() => {
            this.refreshList();
          });
        break;
    }
  }

  onTableActionClickedHandler(event: ITableAction) {
    this.formData = {
      exclusionID: 0,
      applicationNameLike: '',
      windowNameLike: '',
      isHideApplicationName: false,
      isHideWindowName: false,
      isHideScreenshot: false
    };
  }

  onFormActionEventHandler(event: IButtonAction<ExclusionEditModel>) {
    switch (event.action.name) {
      case 'Back':
        this.formData = undefined;
        break;
      case 'Save':
        if (!event.formValid) return;
        this._exclusionService.updateExclusion({ body: event.formData }).subscribe({
          next: () => {
            this._messageServiceWrapper.AddSuccessMessage('Exclusion settings saved successfully');
            this.formData = undefined;
            this.refreshList();
          },
          error: (error) => {
            this._messageServiceWrapper.AddErrorMessage(
              'Failed to save exclusion settings: ' + error.message
            );
          }
        });
    }
  }
}
