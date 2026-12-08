import {
  Component,
  EventEmitter,
  Input,
  OnInit,
  Output,
  SimpleChanges,
  ChangeDetectionStrategy
} from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { CaptureViewListModel } from '../../../modules/client-api/models/capture-view-list-model';
import { CaptureTimeService } from '../../../modules/client-api/services/capture-time.service';
import { TimeCaptureEditModel } from '../../../modules/client-api/models/time-capture-edit-model';
import { ProjectInformationList } from '../../../modules/client-api/models/project-information-list';
import { DialogModule } from '@openng/optimus-ui/dialog';
import { InputTextModule } from '@openng/optimus-ui/inputtext';
import { ButtonModule } from '@openng/optimus-ui/button';
import { TextareaModule } from '@openng/optimus-ui/textarea';
import { ToolbarModule } from '@openng/optimus-ui/toolbar';
import { DatePipe, NgIf } from '@angular/common';
import { DateHelpers } from '../../../helpers/date-helpers';
import { NgSelectModule } from '@ng-select/ng-select';
import { RecentlyCapturedListModel } from 'src/modules/client-api/models';
import { MessageServiceWrapper } from '../../services/message-service-wrapper.service';
import { ReuseRecentCapturesComponent } from '../reuse-recent-captures/reuse-recent-captures.component';

@Component({
  selector: 'app-capture-time',
  templateUrl: './capture-time.component.html',
  styleUrls: ['./capture-time.component.css'],
  changeDetection: ChangeDetectionStrategy.Eager,
  imports: [
    DialogModule,
    ReactiveFormsModule,
    InputTextModule,
    ButtonModule,
    TextareaModule,
    ToolbarModule,
    NgIf,
    DatePipe,
    NgSelectModule,
    ReuseRecentCapturesComponent
  ]
})
export class CaptureTimeComponent implements OnInit {
  @Input() showDialog: boolean = true;
  @Input() startTask: CaptureViewListModel | undefined;
  @Input() endTask: CaptureViewListModel | undefined;
  @Input() formData: CaptureViewListModel | undefined;
  @Output() updated = new EventEmitter<void>();
  @Output() closed = new EventEmitter<void>();

  clientList: string[] = [];
  projectList: string[] = [];
  activityList: string[] = [];
  ticketNumberList: string[] = [];
  recentRefreshKey: number = 0;

  formGroup: FormGroup = new FormGroup<any>({
    // Blank values are allowed so allocated time can be cleared via Clear + Save.
    clientName: new FormControl('', [Validators.nullValidator]),
    projectName: new FormControl('', [Validators.nullValidator]),
    activityName: new FormControl('', [Validators.nullValidator]),
    ticketNumber: new FormControl('', [Validators.nullValidator]),
    description: new FormControl('', [Validators.nullValidator])
  });
  private projectInformation: ProjectInformationList[] = [];
  totalLengthHours: string = '';

  ngOnChanges(changes: SimpleChanges) {
    if (changes['formData'] && this.formData !== undefined) {
      let newData: CaptureViewListModel = changes['formData'].currentValue;
      this.formGroup.controls['clientName'].setValue(newData.clientName ?? '');
      this.formGroup.controls['projectName'].setValue(newData.projectName ?? '');
      this.formGroup.controls['activityName'].setValue(newData.activityName ?? '');
      this.formGroup.controls['ticketNumber'].setValue(newData.ticketNumber ?? '');
      this.formGroup.controls['description'].setValue(newData.description ?? '');
      this.populateProjectList(newData.clientName ?? '');
      this.populateActivityList(newData.clientName ?? '', newData.projectName ?? '');
    } else if (
      (changes['startTask'] || changes['endTask']) &&
      this.startTask !== undefined &&
      this.endTask !== undefined
    ) {
      let lengthInMinutes = DateHelpers.GetDateDifferenceInMinutes(
        new Date(this.startTask.startTime!),
        new Date(this.endTask.endTime!)
      );
      this.totalLengthHours = DateHelpers.ConvertMinutesToHoursFormat(lengthInMinutes);
    }
  }

  constructor(
    private _captureTimeService: CaptureTimeService,
    private _messageServiceWrapper: MessageServiceWrapper
  ) {}

  ngOnInit(): void {
    this.refreshClientProjectActivityList();
  }

  private refreshClientProjectActivityList() {
    this._captureTimeService.getProjectInformationList().subscribe((projectInformation) => {
      this.projectInformation = projectInformation;
      this.populateClientList();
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

  onActivityChangeHandler() {
    this.populateTicketNumberList();
    this.populateTaskDescription();
  }

  onTicketNumberChangeHandler() {
    this.cleanupTicketNumber();
    this.getTicketNumberFromUrl();
    this.populateTaskDescription();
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

  private populateTicketNumberList() {
    let params = this.formGroup.value;
    this._captureTimeService.getTicketLookupList(params).subscribe((ticketNumberList) => {
      this.ticketNumberList = ticketNumberList;
    });
  }

  private populateTaskDescription() {
    if (this.formGroup.controls['description'].value !== '') return;
    let params = this.formGroup.value;
    this._captureTimeService.getLastDescription(params).subscribe((lastDescription) => {
      this.formGroup.controls['description'].setValue(lastDescription);
    });
  }

  private resetInputIfNotInList(itemList: string[], formControlName: string) {
    if (itemList.find((p) => p == this.formGroup.controls[formControlName].value) === undefined) {
      this.formGroup.controls[formControlName].setValue('');
    }
  }

  onSaveClickHandler() {
    if (this.formGroup.invalid) return;
    if (this.startTask == undefined) return;
    if (this.endTask == undefined) return;
    let model: TimeCaptureEditModel = this.formGroup.value;
    model.startTimeCaptureID = this.startTask.timeCaptureID;
    model.endTimeCaptureID = this.endTask.timeCaptureID;
    this._captureTimeService.updateTimeCapture({ body: model }).subscribe(() => {
      this.refreshClientProjectActivityList();
      this.recentRefreshKey++;
      this.updated.emit();

      // Show success toast message
      const ticketPart = model.ticketNumber ? `-"${model.ticketNumber}"` : '';
      const message = `Time captured against "${model.clientName}"-"${model.projectName}"-"${model.activityName}"${ticketPart}`;
      this._messageServiceWrapper.AddSuccessMessage(message);
    });
  }

  onClearClickHandler() {
    this.formGroup.controls['clientName'].setValue('');
    this.formGroup.controls['projectName'].setValue('');
    this.formGroup.controls['activityName'].setValue('');
    this.formGroup.controls['ticketNumber'].setValue('');
    this.formGroup.controls['description'].setValue('');
  }

  onHideHandler() {
    this.closed.emit();
  }

  onReuseRecentClicked(entry: RecentlyCapturedListModel) {
    this.formGroup.controls['clientName'].setValue(entry.clientName);
    this.formGroup.controls['projectName'].setValue(entry.projectName);
    this.formGroup.controls['activityName'].setValue(entry.activityName);
    this.formGroup.controls['ticketNumber'].setValue(entry.ticketNumber);
    this.formGroup.controls['description'].setValue(entry.taskDescription);

    this.populateProjectList(entry.clientName ?? '');
    this.populateActivityList(entry.clientName ?? '', entry.projectName ?? '');
    this.populateTicketNumberList();
  }

  cleanupTicketNumber() {
    let newTicketNumber: string = this.formGroup.controls['ticketNumber'].value.toString();
    if (!newTicketNumber) return;
    const tokens = newTicketNumber.trim().split(/[\t\n\s]+/);
    this.formGroup.controls['ticketNumber'].setValue(tokens[0]);
  }

  getTicketNumberFromUrl() {
    let url: string = this.formGroup.controls['ticketNumber'].value.toString();
    if (!url) return;

    if (url.lastIndexOf('/') + 1 == url.length) {
      url = url.substring(0, url.length - 1);
    }

    // e.g. handle urls like this selectedIssue=HOURGLASS-1
    // and extract the Jira code
    const searchCode = 'selectedIssue=';
    const searchCodeLength = searchCode.length;
    if (url.indexOf(searchCode) > -1) {
      const slicePosition = url.indexOf(searchCode) + searchCodeLength;
      url = url.slice(slicePosition);
      this.formGroup.controls['ticketNumber'].setValue(url);
      return;
    }

    // e.g. normal case where ticket number is at the end of the URL
    url = url.slice(url.lastIndexOf('/') + 1);

    // If we just have numbers, we going to assume that it's a FRESHDESK ticket
    if (Number(url)) url = 'FRESHDESK-' + url;
    this.formGroup.controls['ticketNumber'].setValue(url);
  }

  onDescriptionBlur() {
    let description = this.formGroup.controls['description'].value;
    if (!description) return;

    // Trim and remove newlines, tabs, and extra spaces
    description = description
      .trim()
      .replace(/[\n\r\t]+/g, ' ')
      .replace(/\s+/g, ' ');
    this.formGroup.controls['description'].setValue(description);
  }
}
