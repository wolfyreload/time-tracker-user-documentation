import { Injectable } from '@angular/core';
import { MessageService } from '@openng/optimus-ui/api';

@Injectable({
  providedIn: 'root'
})
export class MessageServiceWrapper {
  constructor(private _messageService: MessageService) {}

  /**
   * Displays a success message toast
   * @param detail The detailed message to display
   * @param summary Optional summary title (defaults to 'Success')
   */
  AddSuccessMessage(detail: string, summary: string = 'Success'): void {
    this._messageService.add({
      severity: 'success',
      summary: summary,
      detail: detail
    });
  }

  /**
   * Displays a warning message toast
   * @param detail The detailed message to display
   * @param summary Optional summary title (defaults to 'Warning')
   */
  AddWarningMessage(detail: string, summary: string = 'Warning'): void {
    this._messageService.add({
      severity: 'warn',
      summary: summary,
      detail: detail
    });
  }

  /**
   * Displays an error message toast
   * @param detail The detailed message to display
   * @param summary Optional summary title (defaults to 'Error')
   */
  AddErrorMessage(detail: string, summary: string = 'Error'): void {
    this._messageService.add({
      severity: 'error',
      summary: summary,
      detail: detail
    });
  }
}
