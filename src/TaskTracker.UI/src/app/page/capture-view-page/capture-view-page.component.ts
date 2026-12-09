// noinspection JSIgnoredPromiseFromCall

import {
  Component,
  Inject,
  LOCALE_ID,
  OnInit,
  OnDestroy,
  ChangeDetectorRef,
  ChangeDetectionStrategy,
  HostListener,
  ElementRef,
  ViewChild
} from '@angular/core';
import { CaptureViewService } from '../../../modules/client-api/services/capture-view.service';
import { CaptureViewListModel } from '../../../modules/client-api/models/capture-view-list-model';
import { ActivatedRoute, Router } from '@angular/router';
import { formatDate, NgForOf, NgIf } from '@angular/common';
import { interval } from 'rxjs';
import { DateHelpers } from '../../../helpers/date-helpers';
import { ToolbarModule } from '@openng/optimus-ui/toolbar';
import { DatePickerModule } from '@openng/optimus-ui/datepicker';
import { FormsModule } from '@angular/forms';
import { InputTextModule } from '@openng/optimus-ui/inputtext';
import { CaptureTimeComponent } from '../../components/capture-time/capture-time.component';
import { CaptureTaskViewComponent } from '../../components/capture-task-view/capture-task-view.component';
import { GlobalConfigurationEditComponent } from '../../components/global-configuration-edit/global-configuration-edit.component';
import { ContextMenuModule } from '@openng/optimus-ui/contextmenu';
import { MenuItem } from '@openng/optimus-ui/api';
import { ExclusionEditComponent } from '../../components/exclusion-edit/exclusion-edit.component';
import { AutoCaptureEditComponent } from '../../components/auto-capture-edit/auto-capture-edit.component';
import { MenuModule } from '@openng/optimus-ui/menu';
import { CaptureTaskPreviewComponent } from '../../components/capture-task-preview/capture-task-preview.component';
import { TaskItemListComponent } from '../../components/task-item-list/task-item-list.component';
import { RetentionSettingsEditComponent } from 'src/app/components/retention-settings-edit/retention-settings-edit.component';
import { HourglassIntegrationEditComponent } from '../../components/hourglass-integration-edit/hourglass-integration-edit.component';
import { ButtonModule } from '@openng/optimus-ui/button';
import { MessageServiceWrapper } from '../../services/message-service-wrapper.service';

@Component({
  selector: 'app-capture-view-page-page',
  templateUrl: './capture-view-page.component.html',
  styleUrls: ['./capture-view-page.component.css'],
  changeDetection: ChangeDetectionStrategy.Eager,
  imports: [
    ToolbarModule,
    DatePickerModule,
    FormsModule,
    NgIf,
    InputTextModule,
    NgForOf,
    CaptureTimeComponent,
    CaptureTaskViewComponent,
    GlobalConfigurationEditComponent,
    ContextMenuModule,
    ExclusionEditComponent,
    AutoCaptureEditComponent,
    MenuModule,
    CaptureTaskPreviewComponent,
    TaskItemListComponent,
    RetentionSettingsEditComponent,
    HourglassIntegrationEditComponent,
    ButtonModule
  ]
})
export class CaptureViewPageComponent implements OnInit, OnDestroy {
  taskList: Array<CaptureViewListModel> = [];
  selectedTaskList: Array<CaptureViewListModel> = [];
  hoverTask: CaptureViewListModel | undefined;
  selectedStartTask: CaptureViewListModel | undefined;
  selectedEndTask: CaptureViewListModel | undefined;
  unallocatedTime: string = '0:00';
  selectedDate: string;
  capturedTime: CaptureViewListModel[] = [];
  formData: CaptureViewListModel | undefined;
  showCaptureDialog: boolean = false;
  showAllocateTimeButton: boolean = false;
  showSegmentList: boolean = false;
  showGlobalSettings: boolean = false;
  contextMenuItems: MenuItem[] = [];
  showExclusionSettings: boolean = false;
  showAutoCaptureSettings: boolean = false;
  showRetentionSettings: boolean = false;
  showHourglassIntegrationSettings: boolean = false;
  private readonly AUTO_REFRESH_INTERVAL = 30 * 1000;
  private readonly MIN_SEARCH_LENGTH = 2;
  private readonly PREVIEW_CLOSE_DELAY_MS = 300;
  private isDraggingRange = false;
  private dragMoved = false;
  private dragAnchorTask: CaptureViewListModel | undefined;
  private dragHoverTask: CaptureViewListModel | undefined;
  private suppressNextActivityClick = false;
  private refreshPendingAfterDrag = false;
  private previewCloseTimer: ReturnType<typeof setTimeout> | undefined;
  private previewDismissed = false;
  private dismissedHoverTask: CaptureViewListModel | undefined;

  @ViewChild('activityBar') private activityBar?: ElementRef<HTMLElement>;
  @ViewChild('timelineBars') private timelineBars?: ElementRef<HTMLElement>;
  @ViewChild('floatingPreview') private floatingPreview?: ElementRef<HTMLElement>;

  constructor(
    @Inject(LOCALE_ID) private locale: string,
    private _captureViewService: CaptureViewService,
    private _activatedRoute: ActivatedRoute,
    private _router: Router,
    private _cdr: ChangeDetectorRef,
    private _messageServiceWrapper: MessageServiceWrapper
  ) {
    this.selectedDate = this._activatedRoute.snapshot.params['date'];
    if (this.selectedDate === undefined) {
      this.selectedDate = formatDate(Date.now(), 'yyyy-MM-dd', this.locale);
    }
  }

  menuItems: MenuItem[] = [
    {
      label: 'Auto Capture',
      command: () => (this.showAutoCaptureSettings = true)
    },
    {
      label: 'Exclusions',
      command: () => (this.showExclusionSettings = true)
    },
    {
      label: 'Global Settings',
      command: () => (this.showGlobalSettings = true)
    },
    {
      label: 'Hourglass Integration',
      command: () => (this.showHourglassIntegrationSettings = true)
    },
    {
      label: 'Retention Settings',
      command: () => {
        this.showRetentionSettings = true;
      }
    }
  ];

  onBackClick() {
    this.clearSelectedTime();
    let date = new Date(this.selectedDate);
    date.setDate(date.getDate() - 1);
    let dateAsString = formatDate(date, 'yyyy-MM-dd', this.locale);
    this._router.navigate(['/capture', dateAsString]);
    this.selectedDate = dateAsString;
    this.refreshTasks(this.selectedDate);
  }

  onForwardClick() {
    this.clearSelectedTime();
    let date = new Date(this.selectedDate);
    date.setDate(date.getDate() + 1);
    let dateAsString = formatDate(date, 'yyyy-MM-dd', this.locale);
    this._router.navigate(['/capture', dateAsString]);
    this.selectedDate = dateAsString;
    this.refreshTasks(this.selectedDate);
  }

  get isToday(): boolean {
    return this.selectedDate === formatDate(Date.now(), 'yyyy-MM-dd', this.locale);
  }

  onTodayClick() {
    this.clearSelectedTime();
    let dateAsString = formatDate(Date.now(), 'yyyy-MM-dd', this.locale);
    this._router.navigate(['/capture', dateAsString]);
    this.selectedDate = dateAsString;
    this.refreshTasks(this.selectedDate);
  }

  get zoom(): number {
    let sessionValue = localStorage.getItem('zoom');
    if (sessionValue === null) return 1;
    return Number.parseFloat(sessionValue);
  }
  set zoom(value: number) {
    localStorage.setItem('zoom', value.toString());
  }

  get searchField(): string {
    let sessionValue = localStorage.getItem('search-field');
    if (sessionValue === null) {
      localStorage.setItem('search-field', '');
    }
    return localStorage.getItem('search-field') as string;
  }
  set searchField(value: string) {
    localStorage.setItem('search-field', value.toString());
  }

  ngOnInit(): void {
    this.refreshTasks(this.selectedDate);
    interval(this.AUTO_REFRESH_INTERVAL).subscribe(() => {
      this.refreshTasks(this.selectedDate);
    });
  }

  ngOnDestroy(): void {
    this.clearPreviewCloseTimer();
  }

  calendarChangeEventHandler() {
    this.clearSelectedTime();
    this.refreshTasks(this.selectedDate);
  }

  refreshTasksAfterAutoCapture() {
    this.refreshTasks(this.selectedDate);
  }

  refreshTasks(date: string) {
    // Replacing taskList mid-drag orphans dragAnchorTask, so defer until mouseup.
    if (this.isDraggingRange) {
      this.refreshPendingAfterDrag = true;
      return;
    }

    let startTaskID = this.selectedStartTask?.timeCaptureID;
    let endTaskID = this.selectedEndTask?.timeCaptureID;

    this._captureViewService.getCaptureList({ date }).subscribe((list) => {
      if (this.isDraggingRange) {
        this.refreshPendingAfterDrag = true;
        return;
      }

      this.taskList = list;

      this.calculateCapturedTimeGrid(list);

      this.onSearchChange();

      if (startTaskID !== undefined) {
        this.selectedStartTask = this.taskList.find((t) => t.timeCaptureID === startTaskID);
      }
      if (endTaskID !== undefined) {
        this.selectedEndTask = this.taskList.find((t) => t.timeCaptureID === endTaskID);
      }

      // Manually trigger change detection to ensure view updates
      this._cdr.detectChanges();
    });
  }

  private calculateCapturedTimeGrid(list: Array<CaptureViewListModel>) {
    let listCopy = JSON.parse(JSON.stringify(list));
    let capturedTime: CaptureViewListModel[] = [];
    for (let i = 0; i < listCopy.length; i++) {
      let currentTask = listCopy[i];

      currentTask.applicationName = undefined;
      currentTask.windowName = undefined;
      currentTask.clientName = currentTask.clientName ?? '';
      currentTask.projectName = currentTask.projectName ?? '';
      currentTask.activityName = currentTask.activityName ?? '';
      currentTask.ticketNumber = currentTask.ticketNumber ?? '';
      currentTask.description = currentTask.description ?? '';

      let previousTask = capturedTime[capturedTime.length - 1];
      if (previousTask === undefined) {
        capturedTime.push(currentTask);
        continue;
      }

      let matchesWithPrevious =
        currentTask.projectName === previousTask.projectName &&
        currentTask.clientName === previousTask.clientName &&
        currentTask.activityName === previousTask.activityName &&
        currentTask.description === previousTask.description &&
        currentTask.ticketNumber === previousTask.ticketNumber;

      if (matchesWithPrevious) {
        previousTask.endTime = currentTask.endTime;
        previousTask.timeInMinutes =
          (previousTask.timeInMinutes ?? 0) +
          Math.floor(
            (new Date(currentTask.endTime!).getTime() -
              new Date(currentTask.startTime!).getTime()) /
              60000
          );
      } else {
        capturedTime.push(currentTask);
      }
    }

    this.capturedTime = capturedTime;
    this.updateUnallocatedTime();
  }

  private updateUnallocatedTime() {
    const minutes = this.capturedTime
      .filter((task) => !task.projectName)
      .reduce((sum, task) => sum + (task.timeInMinutes ?? 0), 0);
    this.unallocatedTime = DateHelpers.ConvertMinutesToHoursFormat(minutes);
  }

  get hasUnallocatedTime(): boolean {
    return this.unallocatedTime !== '0:00';
  }

  get selectionGuidance(): string {
    if (!this.selectedStartTask && !this.selectedEndTask) {
      return 'Click a start and end on the Activity row, or drag across blocks to select a range.';
    }
    if (this.selectedStartTask && !this.selectedEndTask) {
      return 'Click another Activity block to set the end of the range.';
    }
    return '';
  }

  /** Length of the current selection as HH:mm, including a single start block. */
  get selectionDurationLabel(): string {
    const minutes = this.selectionDurationMinutes;
    if (minutes === undefined) return '';
    return CaptureViewPageComponent.formatDurationHhMm(minutes);
  }

  /** Readout shown beside the timeline while a range is being chosen or is set. */
  get selectionDurationText(): string {
    if (!this.selectionDurationLabel) return '';
    const inProgress = this.isDraggingRange || !this.selectedEndTask;
    return `${inProgress ? 'Selecting' : 'Selected'} ${this.selectionDurationLabel}`;
  }

  private get selectionDurationMinutes(): number | undefined {
    if (!this.selectedStartTask) return undefined;

    const endTask = this.selectedEndTask ?? this.selectedStartTask;
    const dateStart = new Date(this.selectedStartTask.startTime!);
    const dateEnd = new Date(endTask.endTime!);
    if (Number.isNaN(dateStart.getTime()) || Number.isNaN(dateEnd.getTime())) {
      return this.selectedStartTask.timeInMinutes;
    }

    return DateHelpers.GetDateDifferenceInMinutes(dateStart, dateEnd);
  }

  capturedDuration(task: CaptureViewListModel): string {
    return CaptureViewPageComponent.formatDurationHhMm(task.timeInMinutes ?? 0);
  }

  /** Ticket number when the block has one, otherwise the client name. */
  capturedBlockTitle(task: CaptureViewListModel): string {
    const ticket = task.ticketNumber?.trim();
    if (ticket) return ticket;
    return task.clientName?.trim() ?? '';
  }

  private static formatDurationHhMm(totalMinutes: number): string {
    const minutes = Math.max(0, Math.round(totalMinutes));
    const hoursPart = Math.floor(minutes / 60);
    const minutesPart = minutes % 60;
    return `${hoursPart.toString().padStart(2, '0')}:${minutesPart.toString().padStart(2, '0')}`;
  }

  onHoverTaskHandler(task: CaptureViewListModel) {
    this.clearPreviewCloseTimer();
    if (this.previewDismissed && task === this.dismissedHoverTask) return;
    this.previewDismissed = false;
    this.dismissedHoverTask = undefined;
    this.hoverTask = task;
  }

  onTimelineEnter() {
    this.clearPreviewCloseTimer();
  }

  onTimelineLeave(event: MouseEvent) {
    if (this.isNodeInside(event.relatedTarget, this.floatingPreview)) {
      this.clearPreviewCloseTimer();
      return;
    }
    this.previewDismissed = false;
    this.dismissedHoverTask = undefined;
    if (this.isDraggingRange) return;
    this.schedulePreviewClose();
  }

  onPreviewEnter() {
    this.clearPreviewCloseTimer();
  }

  onPreviewLeave(event: MouseEvent) {
    if (this.isNodeInside(event.relatedTarget, this.timelineBars)) {
      this.clearPreviewCloseTimer();
      return;
    }
    this.schedulePreviewClose();
  }

  dismissPreview() {
    this.clearPreviewCloseTimer();
    this.previewDismissed = true;
    this.dismissedHoverTask = this.hoverTask;
    this.hoverTask = undefined;
  }

  private hidePreview() {
    this.clearPreviewCloseTimer();
    this.previewDismissed = false;
    this.dismissedHoverTask = undefined;
    this.hoverTask = undefined;
  }

  private schedulePreviewClose() {
    this.clearPreviewCloseTimer();
    this.previewCloseTimer = setTimeout(() => {
      this.previewCloseTimer = undefined;
      this.hidePreview();
    }, this.PREVIEW_CLOSE_DELAY_MS);
  }

  private clearPreviewCloseTimer() {
    if (this.previewCloseTimer === undefined) return;
    clearTimeout(this.previewCloseTimer);
    this.previewCloseTimer = undefined;
  }

  private isNodeInside(target: EventTarget | null, ref?: ElementRef<HTMLElement>): boolean {
    return target instanceof Node && !!ref?.nativeElement.contains(target);
  }

  onActivityMouseDown(task: CaptureViewListModel, event: MouseEvent) {
    if (event.button !== 0) return;
    event.preventDefault();
    this.isDraggingRange = true;
    this.dragMoved = false;
    this.dragAnchorTask = task;
    this.dragHoverTask = task;
  }

  onActivityMouseEnter(task: CaptureViewListModel) {
    this.onHoverTaskHandler(task);
  }

  @HostListener('document:mousemove', ['$event'])
  onActivityDragMove(event: MouseEvent) {
    if (!this.isDraggingRange || !this.dragAnchorTask) return;

    const task = this.activityTaskAtClientX(event.clientX);
    if (!task) return;

    if (!(this.previewDismissed && task === this.dismissedHoverTask)) {
      this.previewDismissed = false;
      this.dismissedHoverTask = undefined;
      this.hoverTask = task;
    }
    if (task === this.dragHoverTask) return;

    this.dragHoverTask = task;
    if (task === this.dragAnchorTask && !this.dragMoved) return;

    this.dragMoved = true;
    this.applySelectedRange(this.dragAnchorTask, task);
  }

  @HostListener('document:mouseup', ['$event'])
  onDocumentMouseUp(event: MouseEvent) {
    const wasDragging = this.isDraggingRange;
    this.finishActivityDrag();
    if (!wasDragging) return;
    if (this.isNodeInside(event.target, this.timelineBars)) return;
    if (this.isNodeInside(event.target, this.floatingPreview)) return;
    this.schedulePreviewClose();
  }

  private finishActivityDrag() {
    if (!this.isDraggingRange) return;
    this.isDraggingRange = false;
    if (this.dragMoved) {
      // Drag mouseup usually lands on a different block than mousedown, so the
      // browser often never fires click. Only suppress that immediate click if it
      // does fire; clear the flag afterward so the next user click works.
      this.suppressNextActivityClick = true;
      setTimeout(() => {
        this.suppressNextActivityClick = false;
      }, 0);
    }
    this.dragAnchorTask = undefined;
    this.dragHoverTask = undefined;
    this.dragMoved = false;

    if (this.refreshPendingAfterDrag) {
      this.refreshPendingAfterDrag = false;
      this.refreshTasks(this.selectedDate);
    }
  }

  private activityTaskAtClientX(clientX: number): CaptureViewListModel | undefined {
    const bar = this.activityBar?.nativeElement;
    if (!bar) return undefined;

    const blocks = bar.querySelectorAll<HTMLElement>('.task-block');
    let low = 0;
    let high = blocks.length - 1;
    while (low <= high) {
      const mid = Math.floor((low + high) / 2);
      const rect = blocks[mid].getBoundingClientRect();
      if (clientX < rect.left) {
        high = mid - 1;
      } else if (clientX >= rect.right) {
        low = mid + 1;
      } else {
        return this.taskList[mid];
      }
    }

    return undefined;
  }

  onActivityGridClickHandler(task: CaptureViewListModel) {
    if (this.suppressNextActivityClick) {
      this.suppressNextActivityClick = false;
      return;
    }

    if (!this.selectedStartTask || this.selectedEndTask) {
      // No selection, or both endpoints already set → start a new range
      this.selectedStartTask = task;
      this.selectedEndTask = undefined;
      this.showAllocateTimeButton = false;
      this.selectedTaskList = [];
      this.showSegmentList = false;
      return;
    }

    this.applySelectedRange(this.selectedStartTask, task);
  }

  private applySelectedRange(startTask: CaptureViewListModel, endTask: CaptureViewListModel) {
    const startIndex = this.taskList.indexOf(startTask);
    const endIndex = this.taskList.indexOf(endTask);
    if (endIndex < startIndex) {
      this.selectedStartTask = endTask;
      this.selectedEndTask = startTask;
    } else {
      this.selectedStartTask = startTask;
      this.selectedEndTask = endTask;
    }

    this.showAllocateTimeButton = true;
    this.updateDetailGrid();
  }

  isRangeEndpoint(task: CaptureViewListModel): boolean {
    return task === this.selectedStartTask || task === this.selectedEndTask;
  }

  isRangeAnchor(task: CaptureViewListModel): boolean {
    return !!this.selectedStartTask && !this.selectedEndTask && task === this.selectedStartTask;
  }

  isInSelectedRange(task: CaptureViewListModel): boolean {
    if (!this.selectedStartTask || !this.selectedEndTask) {
      return false;
    }
    if (this.isRangeEndpoint(task)) {
      return false;
    }

    const startIndex = this.taskList.indexOf(this.selectedStartTask);
    const endIndex = this.taskList.indexOf(this.selectedEndTask);
    const taskIndex = this.taskList.indexOf(task);
    const low = Math.min(startIndex, endIndex);
    const high = Math.max(startIndex, endIndex);
    return taskIndex > low && taskIndex < high;
  }

  private updateDetailGrid() {
    if (!this.selectedStartTask) return;
    if (!this.selectedEndTask) return;

    let startIndex = this.taskList.indexOf(this.selectedStartTask);
    let endIndex = this.taskList.indexOf(this.selectedEndTask);
    const low = Math.min(startIndex, endIndex);
    const high = Math.max(startIndex, endIndex);
    let selectedItems = this.taskList.slice(low, high + 1);
    this.selectedTaskList = JSON.parse(JSON.stringify(selectedItems));
    this.showSegmentList = false;
  }

  toggleSegmentList() {
    this.showSegmentList = !this.showSegmentList;
    // task-item-list mutates times for display; re-clone so reopen stays valid
    if (this.showSegmentList && this.selectedStartTask && this.selectedEndTask) {
      const startIndex = this.taskList.indexOf(this.selectedStartTask);
      const endIndex = this.taskList.indexOf(this.selectedEndTask);
      const low = Math.min(startIndex, endIndex);
      const high = Math.max(startIndex, endIndex);
      this.selectedTaskList = JSON.parse(JSON.stringify(this.taskList.slice(low, high + 1)));
    }
  }

  updatedCaptureTimeHandler() {
    this.selectedStartTask = undefined;
    this.selectedEndTask = undefined;
    this.refreshTasks(this.selectedDate);
    this.showCaptureDialog = false;
    this.showAllocateTimeButton = false;
    this.selectedTaskList = [];
    this.showSegmentList = false;
  }

  closedCaptureTimeHandler() {
    this.showCaptureDialog = false;
  }

  zoomOut() {
    this.zoom = this.zoom - 0.25;
    if (this.zoom <= 1) this.zoom = 1;
    this._cdr.detectChanges();
  }

  zoomIn() {
    this.zoom = this.zoom + 0.25;
    this._cdr.detectChanges();
  }

  onSearchChange() {
    let searchValue: string = this.searchField;
    if (searchValue === undefined || searchValue.length < this.MIN_SEARCH_LENGTH) {
      for (let task of this.taskList) {
        task.searchMatches = false;
      }
      for (let task of this.capturedTime) {
        task.searchMatches = false;
      }
      this._cdr.detectChanges();
      return;
    }
    searchValue = searchValue.toUpperCase();

    for (let task of this.taskList) {
      this.checkForSearchMatchesTasks(task, searchValue);
    }

    for (let task of this.capturedTime) {
      this.checkForSearchMatchesCapturedTime(task, searchValue);
    }

    // Manually trigger change detection after search changes
    this._cdr.detectChanges();
  }

  private checkForSearchMatchesTasks(task: CaptureViewListModel, searchValue: string) {
    let windowName = (task.windowName ?? '').toUpperCase();
    let applicationName = (task.applicationName ?? '').toUpperCase();

    task.searchMatches =
      windowName.indexOf(searchValue) > -1 || applicationName.indexOf(searchValue) > -1;
  }

  private checkForSearchMatchesCapturedTime(task: CaptureViewListModel, searchValue: string) {
    let clientName = (task.clientName ?? '').toUpperCase();
    let projectName = (task.projectName ?? '').toUpperCase();
    let activityName = (task.activityName ?? '').toUpperCase();
    let ticketNumber = (task.ticketNumber ?? '').toUpperCase();
    let description = (task.description ?? '').toUpperCase();

    task.searchMatches =
      clientName.indexOf(searchValue) > -1 ||
      projectName.indexOf(searchValue) > -1 ||
      activityName.indexOf(searchValue) > -1 ||
      ticketNumber.indexOf(searchValue) > -1 ||
      description.indexOf(searchValue) > -1;
  }

  exportClickEventHandler() {
    this._router.navigateByUrl('/time-summary-day/' + this.selectedDate);
  }

  onCapturedClickHandler(task: CaptureViewListModel) {
    this.formData = task;
    if (this.showAllocateTimeButton) {
      this.showCaptureDialog = true;
      return;
    }

    this._messageServiceWrapper.AddWarningMessage(
      'Select a start and end on the Activity row first, then click Captured to allocate.'
    );
  }

  showCaptureContextMenu(event: MouseEvent, task: CaptureViewListModel) {
    if (this.selectedStartTask === undefined || this.selectedEndTask === undefined) return;
    // disable the right click context menu from showing
    event.preventDefault();

    this.contextMenuItems = [
      {
        label: 'Allocate Time',
        icon: 'pi pi-fw pi-calendar-plus',
        command: () => {
          this.formData = task;
          this.showCaptureDialog = true;
        }
      }
    ];
  }

  closeContextMenuHandler() {
    this.contextMenuItems = [];
  }

  clearSelectedTime() {
    this.selectedStartTask = undefined;
    this.selectedEndTask = undefined;
    this.showAllocateTimeButton = false;
    this.selectedTaskList = [];
    this.showSegmentList = false;
  }
}
