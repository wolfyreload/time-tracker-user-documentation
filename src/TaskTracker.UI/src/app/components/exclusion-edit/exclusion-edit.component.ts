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

@Component({
  selector: 'app-exclusion-edit',
  templateUrl: './exclusion-edit.component.html',
  styleUrls: ['./exclusion-edit.component.css'],
  imports: [DialogModule, ReactiveFormsModule, FormWrapperModule, TableWrapperModule, NgIf],
  standalone: true
})
export class ExclusionEditComponent implements OnInit {
  @Output() onClosedEvent = new EventEmitter<void>();
  showDialog: boolean = true;

  tableInfo: ITable<ExclusionListModel> = {
    stateKey: 'exclusion-edit-table',
    columnList: [
      { field: 'applicationNameLike', header: 'Application Name' },
      { field: 'windowNameLike', header: 'Window Name' },
      { field: 'isHideApplicationName', header: 'Hide Application' },
      { field: 'isHideWindowName', header: 'Hide Window' },
      { field: 'isHideScreenshot', header: 'Hide Screenshot' }
    ],
    rowButtonList: [{ name: 'Edit' }, { name: 'Delete' }],
    tableActionButtonList: [{ name: 'Add' }]
  };
  tableData: Array<ExclusionListModel> | undefined;
  form: IForm<ExclusionEditModel> = {
    formName: 'exclusion-edit',
    fieldList: [
      { name: 'applicationNameLike', title: 'Application Name' },
      { name: 'windowNameLike', title: 'Window Name' },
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

  constructor(private _exclusionService: ExclusionService) {}

  ngOnInit(): void {
    this.refreshList();
  }

  private refreshList() {
    this._exclusionService.GetExclusionList().subscribe((list) => {
      this.tableData = list;
    });
  }

  onHideHandler() {
    this.onClosedEvent.emit();
  }

  onRowActionClickedHandler(event: ITableRowAction<ExclusionListModel>) {
    switch (event.action.name) {
      case 'Edit':
        this.formData = event.rowData;
        break;
      case 'Delete':
        this._exclusionService.DeleteExclusion(event.rowData.exclusionID).subscribe(() => {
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

  onFormButtonActionEventHandler(event: IButtonAction<ExclusionEditModel>) {
    switch (event.action.name) {
      case 'Back':
        this.formData = undefined;
        break;
      case 'Save':
        if (!event.formValid) return;
        this._exclusionService.UpdateExclusion(event.data).subscribe(() => {
          this.formData = undefined;
          this.refreshList();
        });
    }
  }
}
