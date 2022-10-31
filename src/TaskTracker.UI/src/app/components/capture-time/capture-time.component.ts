import { Component, EventEmitter, Input, OnInit, Output } from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { CaptureViewListModel } from '../../../modules/client-api/models/capture-view-list-model';
import { CaptureTimeService } from '../../../modules/client-api/services/capture-time.service';
import { TimeCaptureEditModel } from '../../../modules/client-api/models/time-capture-edit-model';
import { ProjectInformationList } from '../../../modules/client-api/models/project-information-list';

@Component({
  selector: 'app-capture-time',
  templateUrl: './capture-time.component.html',
  styleUrls: ['./capture-time.component.css']
})
export class CaptureTimeComponent implements OnInit {
  @Input() startTask: CaptureViewListModel | undefined;
  @Input() endTask: CaptureViewListModel | undefined;
  @Output() updated = new EventEmitter<void>();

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

  constructor(private _captureTimeService: CaptureTimeService) {}

  ngOnInit(): void {
    this._captureTimeService
      .apiCaptureTimeGetProjectInformationListGet$Json()
      .subscribe((projectInformation) => {
        this.projectInformation = projectInformation;
        let clientItems = [...new Set(this.projectInformation.map((p) => p.clientName))];

        for (let client of clientItems) {
          this.clientList.push({ value: client, label: client });
        }
      });
  }

  onClientChangeHandler(event: any) {
    let clientName = event.value;
    let duplicateProjectNames = this.projectInformation
      .filter((c) => c.clientName == clientName)
      .map((p) => p.projectName);
    let projectItems = [...new Set(duplicateProjectNames)];

    for (let project of projectItems) {
      this.projectList.push({ value: project, label: project });
    }
  }

  onProjectChangeHandler(event: any) {
    let projectName = event.value;
    let duplicateActivityNames = this.projectInformation
      .filter((c) => c.projectName == projectName)
      .map((p) => p.activityName);
    let ActivityItems = [...new Set(duplicateActivityNames)];

    for (let activity of ActivityItems) {
      this.activityList.push({ value: activity, label: activity });
    }
  }

  onSaveClickHandler() {
    if (this.startTask == undefined) return;
    if (this.endTask == undefined) return;
    let model: TimeCaptureEditModel = this.formGroup.value;
    model.startTimeCaptureID = this.startTask.timeCaptureID;
    model.endTimeCaptureID = this.endTask.timeCaptureID;
    this._captureTimeService.apiCaptureTimeUpdateTimeCapturePost({ body: model }).subscribe(() => {
      this.updated.emit();
    });
  }

  onDeleteClickHandler() {
    if (this.startTask == undefined) return;
    if (this.endTask == undefined) return;
    let model: TimeCaptureEditModel = {
      startTimeCaptureID: this.startTask.timeCaptureID,
      endTimeCaptureID: this.endTask.timeCaptureID,
      clientName: '',
      projectName: '',
      activityName: '',
      ticketNumber: '',
      description: ''
    };
    this._captureTimeService.apiCaptureTimeUpdateTimeCapturePost({ body: model }).subscribe(() => {
      this.updated.emit();
    });
  }
}
