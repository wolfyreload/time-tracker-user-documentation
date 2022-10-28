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
  hoverTask: CaptureViewListModel | undefined;
  screenshot: string | undefined;
  selectedStartTask: CaptureViewListModel | undefined;
  selectedEndTask: CaptureViewListModel | undefined;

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
    this.hoverTask = task;
  }

  onStartGridClickHandler(task: CaptureViewListModel) {
    this.selectedStartTask = task;
  }

  onEndGridClickHandler(task: CaptureViewListModel) {
    this.selectedEndTask = task;

  }
}
