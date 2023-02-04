import { Component, EventEmitter, OnInit, Output } from '@angular/core';
import { DialogModule } from 'primeng/dialog';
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
import { AutoCaptureService } from '../../../modules/client-api/services/auto-capture.service';
import { AutoCaptureListModel } from '../../../modules/client-api/models/auto-capture-list-model';
import { AutoCaptureEditModel } from '../../../modules/client-api/models/auto-capture-edit-model';

@Component({
  selector: 'app-auto-capture-edit',
  templateUrl: './auto-capture-edit.component.html',
  styleUrls: ['./auto-capture-edit.component.css'],
  imports: [DialogModule, ReactiveFormsModule, FormWrapperModule, TableWrapperModule, NgIf],
  standalone: true
})
export class AutoCaptureEditComponent implements OnInit {
  @Output() onClosedEvent = new EventEmitter<void>();
  showDialog: boolean = true;

  tableInfo: ITable<AutoCaptureListModel> = {
    stateKey: 'exclusion-edit-table',
    columnList: [
      { name: 'applicationName', title: 'Application Name' },
      { name: 'windowName', title: 'Window Name' },
      { name: 'clientName', title: 'Client Name' },
      { name: 'projectName', title: 'Project Name' },
      { name: 'activityName', title: 'Activity Name' },
      { name: 'ticketNumber', title: 'Ticket Number' },
      { name: 'description', title: 'Description' }
    ],
    rowButtonList: [{ name: 'Edit' }, { name: 'Delete' }],
    tableActionButtonList: [{ name: 'Add' }]
  };
  tableData: Array<AutoCaptureListModel> = [];
  form: IForm<AutoCaptureEditModel> = {
    fieldList: [
      { name: 'applicationName', title: 'Application Name Like' },
      { name: 'windowName', title: 'Window Name Like' },
      { name: 'clientName', title: 'Client Name', controlSize: 3 },
      { name: 'projectName', title: 'Project Name', controlSize: 3 },
      { name: 'activityName', title: 'Activity Name', controlSize: 3 },
      { name: 'ticketNumber', title: 'Ticket Number', controlSize: 3 },
      {
        name: 'description',
        title: 'Description',
        controlSize: 12
      }
    ],
    buttonList: [{ name: 'Back' }, { name: 'Save' }]
  };
  formData: AutoCaptureEditModel | undefined;

  constructor(private _autoCaptureService: AutoCaptureService) {}

  ngOnInit(): void {
    this.refreshList();
  }

  private refreshList() {
    this._autoCaptureService.GetAutoCaptureList().subscribe((list) => {
      this.tableData = list;
    });
  }

  onHideHandler() {
    this.onClosedEvent.emit();
  }

  onTableRowActionClickedHandler(event: ITableRowAction<AutoCaptureEditModel>) {
    switch (event.action.name) {
      case 'Edit':
        this.formData = event.rowData;
        break;
      case 'Delete':
        this._autoCaptureService
          .DeleteAutoCaptureItem(event.rowData.autoCaptureID)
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
        this._autoCaptureService.UpdateAutoCaptureItem(event.formData).subscribe(() => {
          this.formData = undefined;
          this.refreshList();
        });
    }
  }
}
