import { TimeSummaryListModel } from '../modules/client-api/models/time-summary-list-model';

export class TimeHelpers {
  static MinutesToHoursFormat(timeTakenInMinutes: number): string {
    let hoursPart = Math.floor(timeTakenInMinutes / 60);
    let minutesPart = timeTakenInMinutes % 60;
    let formattedHour =
      hoursPart.toString().padStart(2, '0') + ':' + minutesPart.toString().padStart(2, '0');
    return formattedHour;
  }

  static GetTotalMinutes(itemList: Array<TimeSummaryListModel>): number {
    let totalMinutes = 0;
    for (let item of itemList) {
      totalMinutes += item.timeTakenInMinutes ?? 0;
    }
    return totalMinutes;
  }

  static GetTotalMinutesRounded(itemList: Array<TimeSummaryListModel>): number {
    let totalMinutes = 0;
    for (let item of itemList) {
      totalMinutes += item.timeTakenInMinutesRounded ?? 0;
    }
    return totalMinutes;
  }
}
