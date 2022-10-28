import {Component, Inject, LOCALE_ID, OnInit} from '@angular/core';
import {CaptureViewService} from "../../../modules/client-api/services/capture-view.service";
import {CaptureViewListModel} from "../../../modules/client-api/models/capture-view-list-model";
import {ActivatedRoute} from "@angular/router";
import {formatDate} from '@angular/common';

@Component({
  selector: 'app-capture-view-page-page',
  templateUrl: './capture-view-page.component.html',
  styleUrls: ['./capture-view-page.component.css']
})
export class CaptureViewPageComponent implements OnInit {
  taskList: Array<CaptureViewListModel> = [];
  selectedTask: CaptureViewListModel | undefined;
  screenshot: string | undefined;

  constructor(@Inject(LOCALE_ID) private locale: string, private _captureViewService: CaptureViewService, private _route: ActivatedRoute) {
  }

  ngOnInit(): void {
    let date = this._route.snapshot.params["date"];
    if (date === undefined) {
      date = formatDate(Date.now(), 'yyyy-MM-dd', this.locale);
    }
    this._captureViewService.apiCaptureViewGetCaptureListGet$Json({date: date}).subscribe(list => {
      this.taskList = list;
    });
  }


  onHoverTaskHandler(task: CaptureViewListModel) {
    this.selectedTask = task;
    this._captureViewService.apiCaptureViewGetScreenshotTimeCaptureIdGet$Json({timeCaptureID: task.timeCaptureID!}).subscribe(screenshot => {
      this.screenshot = "data:image/jpeg;base64," + screenshot.screenshotData;
    })
  }
}
