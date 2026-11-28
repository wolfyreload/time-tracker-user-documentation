import {
  ChangeDetectionStrategy,
  ChangeDetectorRef,
  Component,
  EventEmitter,
  Input,
  OnChanges,
  OnInit,
  Output,
  SimpleChanges
} from '@angular/core';
import { NgForOf, NgIf } from '@angular/common';
import { InputTextModule } from '@openng/optimus-ui/inputtext';
import { RecentlyCapturedListModel } from 'src/modules/client-api/models';
import { CaptureTimeService } from 'src/modules/client-api/services';

@Component({
  selector: 'app-reuse-recent-captures',
  templateUrl: './reuse-recent-captures.component.html',
  styleUrls: ['./reuse-recent-captures.component.css'],
  changeDetection: ChangeDetectionStrategy.Eager,
  imports: [NgIf, NgForOf, InputTextModule]
})
export class ReuseRecentCapturesComponent implements OnInit, OnChanges {
  @Input() active: boolean = false;
  @Input() refreshKey: number = 0;
  @Output() entrySelected = new EventEmitter<RecentlyCapturedListModel>();

  allEntries: RecentlyCapturedListModel[] = [];
  search: string = '';

  private readonly ENTRY_LIMIT = 8;
  private readonly DESCRIPTION_PREVIEW_LENGTH = 60;

  constructor(
    private _captureTimeService: CaptureTimeService,
    private _cdr: ChangeDetectorRef
  ) {}

  get filteredEntries(): RecentlyCapturedListModel[] {
    const query = this.search.trim().toUpperCase();
    const source = !query
      ? this.allEntries
      : this.allEntries.filter((entry) => this.matchesSearch(entry, query));
    return source.slice(0, this.ENTRY_LIMIT);
  }

  ngOnInit(): void {
    this.reload();
  }

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['active'] && this.active) {
      this.search = '';
      this.reload();
      return;
    }

    if (changes['refreshKey'] && !changes['refreshKey'].firstChange) {
      this.reload();
    }
  }

  reload(): void {
    this._captureTimeService.getRecentlyCapturedList().subscribe((results) => {
      this.allEntries = results ?? [];
      this._cdr.detectChanges();
    });
  }

  onSearchInput(event: Event): void {
    const target = event.target as HTMLInputElement;
    this.search = target.value ?? '';
  }

  onEntryClick(entry: RecentlyCapturedListModel): void {
    this.entrySelected.emit(entry);
  }

  primaryLabel(entry: RecentlyCapturedListModel): string {
    return [entry.clientName, entry.projectName, entry.activityName].filter((p) => !!p).join(' · ');
  }

  descriptionPreview(entry: RecentlyCapturedListModel): string {
    const description = (entry.taskDescription ?? '').trim();
    if (!description) return '';
    if (description.length <= this.DESCRIPTION_PREVIEW_LENGTH) return description;
    return description.slice(0, this.DESCRIPTION_PREVIEW_LENGTH - 1) + '…';
  }

  entryTitle(entry: RecentlyCapturedListModel): string {
    return [
      entry.clientName,
      entry.projectName,
      entry.activityName,
      entry.ticketNumber,
      entry.taskDescription
    ]
      .filter((p) => !!p)
      .join(' · ');
  }

  private matchesSearch(entry: RecentlyCapturedListModel, query: string): boolean {
    const haystack = [
      entry.clientName,
      entry.projectName,
      entry.activityName,
      entry.ticketNumber,
      entry.taskDescription
    ]
      .filter((part) => !!part)
      .join(' ')
      .toUpperCase();
    return haystack.indexOf(query) > -1;
  }
}
