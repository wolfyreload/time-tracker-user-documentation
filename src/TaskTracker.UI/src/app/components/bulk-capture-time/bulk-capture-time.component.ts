import { Component, EventEmitter, Input, Output, ChangeDetectionStrategy } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { CaptureTimeService } from '../../../modules/client-api/services/capture-time.service';
import { ProjectInformationList } from '../../../modules/client-api/models/project-information-list';
import { DialogModule } from '@openng/optimus-ui/dialog';
import { InputTextModule } from '@openng/optimus-ui/inputtext';
import { ButtonModule } from '@openng/optimus-ui/button';
import { TextareaModule } from '@openng/optimus-ui/textarea';
import { ToolbarModule } from '@openng/optimus-ui/toolbar';
import { NgSelectModule } from '@ng-select/ng-select';
import { CaptureTimeBulkService } from '../../../modules/client-api/services/capture-time-bulk.service';
import { TimeCaptureBulkUpdateModel } from '../../../modules/client-api/models/time-capture-bulk-update-model';
import { TimeCaptureBulkItemModel } from '../../../modules/client-api/models/time-capture-bulk-item-model';
import { RecentlyCapturedListModel } from '../../../modules/client-api/models/recently-captured-list-model';
import { MessageServiceWrapper } from '../../services/message-service-wrapper.service';
import { ReuseRecentCapturesComponent } from '../reuse-recent-captures/reuse-recent-captures.component';

@Component({
  selector: 'app-bulk-capture-time',
  templateUrl: './bulk-capture-time.component.html',
  styleUrls: ['./bulk-capture-time.component.css'],
  changeDetection: ChangeDetectionStrategy.Eager,
  imports: [
    DialogModule,
    ReactiveFormsModule,
    InputTextModule,
    ButtonModule,
    TextareaModule,
    ToolbarModule,
    NgSelectModule,
    ReuseRecentCapturesComponent
  ]
})
export class BulkCaptureTimeComponent {
  @Input() selectedDate!: string;
  @Input() formData!: TimeCaptureBulkItemModel;
  @Output() updated = new EventEmitter<void>();
  @Output() closed = new EventEmitter<void>();

  showDialog: boolean = true;
  clientList: string[] = [];
  projectList: string[] = [];
  activityList: string[] = [];
  recentRefreshKey: number = 0;

  formGroup: FormGroup = new FormGroup<any>({
    // Blank values are allowed so allocated time can be cleared via Clear + Save.
    clientName: new FormControl('', [Validators.nullValidator]),
    projectName: new FormControl('', [Validators.nullValidator]),
    activityName: new FormControl('', [Validators.nullValidator]),
    ticketNumber: new FormControl('', [Validators.nullValidator]),
    taskDescription: new FormControl('', [Validators.nullValidator])
  });
  private projectInformation: ProjectInformationList[] = [];

  constructor(
    private _captureTimeService: CaptureTimeService,
    private _bulkCaptureTimeService: CaptureTimeBulkService,
    private _messageServiceWrapper: MessageServiceWrapper
  ) {}

  ngOnInit(): void {
    this.refreshClientProjectActivityList();
  }

  private refreshClientProjectActivityList() {
    this._captureTimeService.getProjectInformationList().subscribe((projectInformation) => {
      this.projectInformation = projectInformation;
      this.populateClientList();
      this.formGroup.controls['clientName'].setValue(this.formData.clientName ?? '');
      this.populateProjectList(this.formData.clientName ?? '');
      this.formGroup.controls['projectName'].setValue(this.formData.projectName ?? '');
      this.populateActivityList(this.formData.clientName ?? '', this.formData.projectName ?? '');
      this.formGroup.controls['activityName'].setValue(this.formData.activityName ?? '');
      this.formGroup.controls['ticketNumber'].setValue(this.formData.ticketNumber ?? '');
      this.formGroup.controls['taskDescription'].setValue(this.formData.taskDescription ?? '');
    });
  }

  onClientChangeHandler(clientName: string) {
    this.populateProjectList(clientName);
    this.resetInputIfNotInList(this.projectList, 'projectName');
    let projectName = this.formGroup.controls['projectName'].value;
    this.populateActivityList(clientName, projectName);
    this.resetInputIfNotInList(this.activityList, 'activityName');
  }

  onProjectChangeHandler(projectName: string) {
    let clientName = this.formGroup.controls['clientName'].value;
    this.populateActivityList(clientName, projectName);
    this.resetInputIfNotInList(this.activityList, 'activityName');
  }

  private populateClientList() {
    this.clientList = [...new Set(this.projectInformation.map((p) => p.clientName ?? ''))];
  }

  private populateProjectList(clientName: string) {
    let duplicateProjectNames = this.projectInformation
      .filter((c) => c.clientName == clientName)
      .map((p) => p.projectName ?? '');
    this.projectList = [...new Set(duplicateProjectNames)];
  }

  private populateActivityList(clientName: string, projectName: string) {
    let duplicateActivityNames = this.projectInformation
      .filter((c) => c.clientName == clientName && c.projectName == projectName)
      .map((p) => p.activityName ?? '');
    this.activityList = [...new Set(duplicateActivityNames)];
  }

  private resetInputIfNotInList(itemList: string[], formControlName: string) {
    if (itemList.find((p) => p == this.formGroup.controls[formControlName].value) === undefined) {
      this.formGroup.controls[formControlName].setValue('');
    }
  }

  onSaveClickHandler() {
    if (this.formGroup.invalid) return;
    let model: TimeCaptureBulkUpdateModel = {
      date: this.selectedDate,
      oldValues: this.formData as any,
      newValues: this.formGroup.value
    };
    this._bulkCaptureTimeService.bulkUpdateTimeCapture({ body: model }).subscribe(() => {
      this.recentRefreshKey++;
      this.updated.emit();

      // Show success toast message
      const formValues = this.formGroup.value;
      const ticketPart = formValues.ticketNumber ? `-"${formValues.ticketNumber}"` : '';
      const message = `Time captured against "${formValues.clientName}"-"${formValues.projectName}"-"${formValues.activityName}"${ticketPart}`;
      this._messageServiceWrapper.AddSuccessMessage(message);
    });
  }

  onClearClickHandler() {
    this.formGroup.controls['clientName'].setValue('');
    this.formGroup.controls['projectName'].setValue('');
    this.formGroup.controls['activityName'].setValue('');
    this.formGroup.controls['ticketNumber'].setValue('');
    this.formGroup.controls['taskDescription'].setValue('');
  }

  onHideHandler() {
    this.closed.emit();
  }

  onReuseRecentClicked(entry: RecentlyCapturedListModel) {
    this.formGroup.controls['clientName'].setValue(entry.clientName);
    this.formGroup.controls['projectName'].setValue(entry.projectName);
    this.formGroup.controls['activityName'].setValue(entry.activityName);
    this.formGroup.controls['ticketNumber'].setValue(entry.ticketNumber);
    this.formGroup.controls['taskDescription'].setValue(entry.taskDescription);

    this.populateProjectList(entry.clientName ?? '');
    this.populateActivityList(entry.clientName ?? '', entry.projectName ?? '');
  }
}
