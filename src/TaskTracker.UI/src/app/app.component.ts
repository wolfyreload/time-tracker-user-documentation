import {Component, OnInit} from '@angular/core';
import {CaptureViewService} from "../modules/client-api/services/capture-view.service";

@Component({
  selector: 'app-root',
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.css']
})
export class AppComponent implements OnInit {
  title = 'TaskTracker.UI';

  constructor() {

  }

  ngOnInit(): void {

  }


}
