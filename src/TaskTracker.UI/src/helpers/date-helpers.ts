export class DateHelpers {
  public static ConvertMinutesToHoursFormat(timeInMinutes: number): string {
    let hoursPart = Math.floor(timeInMinutes / 60);
    let minutesPart = timeInMinutes % 60;

    return hoursPart + ':' + minutesPart.toString().padStart(2, '0');
  }

  public static GetDateDifferenceInMinutes(startDate: Date, endDate: Date): number {
    return Math.floor((endDate.getTime() - startDate.getTime()) / 1000 / 60);
  }
}
