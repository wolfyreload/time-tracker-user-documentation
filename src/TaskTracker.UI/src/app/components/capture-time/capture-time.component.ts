import { Component, EventEmitter, Input, OnInit, Output } from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { CaptureViewListModel } from '../../../modules/client-api/models/capture-view-list-model';
import { CaptureTimeService } from '../../../modules/client-api/services/capture-time.service';
import { TimeCaptureEditModel } from '../../../modules/client-api/models/time-capture-edit-model';

@Component({
  selector: 'app-capture-time',
  templateUrl: './capture-time.component.html',
  styleUrls: ['./capture-time.component.css']
})
export class CaptureTimeComponent implements OnInit {
  @Input() startTask!: CaptureViewListModel;
  @Input() endTask!: CaptureViewListModel;
  @Output() updated = new EventEmitter<void>();

  formGroup: FormGroup = new FormGroup<any>({
    clientName: new FormControl('', [Validators.required]),
    projectName: new FormControl('', [Validators.required]),
    ticketNumber: new FormControl('', [Validators.nullValidator]),
    description: new FormControl('', [Validators.required])
  });

  constructor(private _captureTimeService: CaptureTimeService) {}

  ngOnInit(): void {}

  onSaveClickHandler() {
    let model: TimeCaptureEditModel = this.formGroup.value;
    model.startTimeCaptureID = this.startTask.timeCaptureID;
    model.endTimeCaptureID = this.endTask.timeCaptureID;
    this._captureTimeService.apiCaptureTimeUpdateTimeCapturePost({ body: model }).subscribe(() => {
      this.updated.emit();
    });
  }
}
