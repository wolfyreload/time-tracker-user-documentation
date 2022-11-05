import { Component, EventEmitter, Input, OnInit, Output, SimpleChanges } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { CaptureViewListModel } from '../../../modules/client-api/models/capture-view-list-model';
import { CaptureTimeService } from '../../../modules/client-api/services/capture-time.service';
import { TimeCaptureEditModel } from '../../../modules/client-api/models/time-capture-edit-model';
import { ProjectInformationList } from '../../../modules/client-api/models/project-information-list';
import { DialogModule } from 'primeng/dialog';
import { InputTextModule } from 'primeng/inputtext';
import { ButtonModule } from 'primeng/button';
import { InputTextareaModule } from 'primeng/inputtextarea';
import { ToolbarModule } from 'primeng/toolbar';
import { DatePipe, NgIf } from '@angular/common';
import { DateHelpers } from '../../../helpers/date-helpers';
import { NgSelectModule } from '@ng-select/ng-select';

@Component({
  selector: 'app-capture-time',
  templateUrl: './capture-time.component.html',
  styleUrls: ['./capture-time.component.css'],
  imports: [
    DialogModule,
    ReactiveFormsModule,
    InputTextModule,
    ButtonModule,
    InputTextareaModule,
    ToolbarModule,
    NgIf,
    DatePipe,
    NgSelectModule
  ],
  standalone: true
})
export class CaptureTimeComponent implements OnInit {
  @Input() showDialog: boolean = true;
  @Input() startTask: CaptureViewListModel | undefined;
  @Input() endTask: CaptureViewListModel | undefined;
  @Input() formData: CaptureViewListModel | undefined;
  @Output() updated = new EventEmitter<void>();
  @Output() closed = new EventEmitter<void>();

  clientList: any[] = [];
  projectList: any[] = [];
  activityList: any[] = [];

  formGroup: FormGroup = new FormGroup<any>({
    clientName: new FormControl('', [Validators.required]),
    projectName: new FormControl('', [Validators.required]),
    activityName: new FormControl('', [Validators.required]),
    ticketNumber: new FormControl('', [Validators.nullValidator]),
    description: new FormControl('', [Validators.required])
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
    } else if (
      (changes['startTask'] || changes['endTask']) &&
      this.startTask !== undefined &&
      this.endTask !== undefined
    ) {
      let lengthInMinutes = DateHelpers.GetDateDifferenceInMinutes(
        new Date(this.startTask.startTime),
        new Date(this.endTask.endTime)
      );
      this.totalLengthHours = DateHelpers.ConvertMinutesToHoursFormat(lengthInMinutes);
    }
  }

  constructor(private _captureTimeService: CaptureTimeService) {}

  ngOnInit(): void {
    this._captureTimeService.GetProjectInformationList().subscribe((projectInformation) => {
      this.projectInformation = projectInformation;
      this.clientList = [...new Set(this.projectInformation.map((p) => p.clientName))];
    });
  }

  onClientChangeHandler(clientName: string) {
    let duplicateProjectNames = this.projectInformation
      .filter((c) => c.clientName == clientName)
      .map((p) => p.projectName);
    this.projectList = [...new Set(duplicateProjectNames)];
  }

  onProjectChangeHandler(projectName: string) {
    let duplicateActivityNames = this.projectInformation
      .filter((c) => c.projectName == projectName)
      .map((p) => p.activityName);
    this.activityList = [...new Set(duplicateActivityNames)];
  }

  onSaveClickHandler() {
    if (this.startTask == undefined) return;
    if (this.endTask == undefined) return;
    let model: TimeCaptureEditModel = this.formGroup.value;
    model.startTimeCaptureID = this.startTask.timeCaptureID;
    model.endTimeCaptureID = this.endTask.timeCaptureID;
    this._captureTimeService.UpdateTimeCapture(model).subscribe(() => {
      this.updated.emit();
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
}
