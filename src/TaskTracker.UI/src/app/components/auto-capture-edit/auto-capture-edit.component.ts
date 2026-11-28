import { Component, EventEmitter, OnInit, Output, ChangeDetectionStrategy } from '@angular/core';
import { DialogModule } from '@openng/optimus-ui/dialog';
import { ReactiveFormsModule } from '@angular/forms';
import { FormWrapperModule, IButtonAction, IControlType, IForm } from '@ui-components/form-wrapper';
import {
  ITable,
  ITableAction,
  ITableRowAction,
  TableWrapperModule
} from '@ui-components/table-wrapper';
import { NgIf } from '@angular/common';
import { AutoCaptureService } from '../../../modules/client-api/services/auto-capture.service';
import { AutoCaptureListModel } from '../../../modules/client-api/models/auto-capture-list-model';
import { AutoCaptureEditModel } from '../../../modules/client-api/models/auto-capture-edit-model';
import { MessageServiceWrapper } from '../../services/message-service-wrapper.service';

@Component({
  selector: 'app-auto-capture-edit',
  templateUrl: './auto-capture-edit.component.html',
  styleUrls: ['./auto-capture-edit.component.css'],
  changeDetection: ChangeDetectionStrategy.Eager,
  imports: [DialogModule, ReactiveFormsModule, FormWrapperModule, TableWrapperModule, NgIf]
})
export class AutoCaptureEditComponent implements OnInit {
  @Output() onClosedEvent = new EventEmitter<void>();
  @Output() onEditEvent = new EventEmitter<void>();
  showDialog: boolean = true;

  tableInfo: ITable<AutoCaptureListModel> = {
    stateKey: 'auto-capture-edit-table',
    columnList: [
      { name: 'windowName', title: 'Window Name' },
      { name: 'applicationName', title: 'Application Name' },
      { name: 'clientName', title: 'Client Name' },
      { name: 'projectName', title: 'Project Name' },
      { name: 'activityName', title: 'Activity Name' },
      { name: 'ticketNumber', title: 'Ticket Number' },
      { name: 'description', title: 'Description' }
    ],
    rowButtonList: [{ name: 'Edit' }, { name: 'Clone' }, { name: 'Delete' }],
    tableActionButtonList: [{ name: 'Add' }]
  };
  tableData: AutoCaptureListModel[] | undefined;
  form: IForm<AutoCaptureEditModel> = {
    fieldList: [
      { name: 'windowName', title: 'Window Name Like' },
      { name: 'applicationName', title: 'Application Name Like' },
      { name: 'clientName', title: 'Client Name', controlSize: 3 },
      { name: 'projectName', title: 'Project Name', controlSize: 3 },
      { name: 'activityName', title: 'Activity Name', controlSize: 3 },
      { name: 'ticketNumber', title: 'Ticket Number', controlSize: 3 },
      {
        name: 'description',
        title: 'Description',
        controlSize: 12,
        controlType: IControlType.textarea
      },
      {
        name: 'fromDate',
        title: 'From Date',
        controlSize: 2,
        controlType: IControlType.textbox
      }
    ],
    buttonList: [{ name: 'Back' }, { name: 'Save' }]
  };
  formData: AutoCaptureEditModel | undefined;

  constructor(
    private _autoCaptureService: AutoCaptureService,
    private _messageServiceWrapper: MessageServiceWrapper
  ) {}

  ngOnInit(): void {
    this.refreshList();
  }

  private refreshList() {
    this._autoCaptureService.getAutoCaptureList().subscribe((list) => {
      this.tableData = list;
    });
  }

  onHideHandler() {
    this.onClosedEvent.emit();
  }

  onTableRowActionClickedHandler(event: ITableRowAction<AutoCaptureEditModel>) {
    const currentDate = new Date();
    const dateString = currentDate.toISOString().slice(0, 10);
    switch (event.action.name) {
      case 'Edit':
        this.formData = { ...event.rowData, fromDate: dateString };
        break;
      case 'Clone':
        this.formData = { ...event.rowData, fromDate: dateString, autoCaptureID: 0 };
        break;
      case 'Delete':
        this._autoCaptureService
          .deleteAutoCaptureItem({ id: event.rowData.autoCaptureID })
          .subscribe(() => {
            this.refreshList();
          });
        break;
    }
  }

  onTableActionClickedHandler(event: ITableAction) {
    this.formData = {
      autoCaptureID: 0,
      applicationName: '',
      windowName: '',
      clientName: '',
      projectName: '',
      activityName: '',
      ticketNumber: '',
      description: ''
    };
  }

  onFormActionEventHandler(event: IButtonAction<AutoCaptureEditModel>) {
    switch (event.action.name) {
      case 'Back':
        this.formData = undefined;
        break;
      case 'Save':
        if (!event.formValid) return;
        this._autoCaptureService.updateAutoCaptureItem({ body: event.formData }).subscribe({
          next: () => {
            this._messageServiceWrapper.AddSuccessMessage(
              'Auto capture settings saved successfully'
            );
            this.formData = undefined;
            this.refreshList();
            this.onEditEvent.emit();
          },
          error: (error) => {
            this._messageServiceWrapper.AddErrorMessage(
              'Failed to save auto capture settings: ' + error.message
            );
          }
        });
    }
  }
}
