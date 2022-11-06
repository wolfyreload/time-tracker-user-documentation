import { Component, EventEmitter, OnInit, Output } from '@angular/core';
import { DialogModule } from 'primeng/dialog';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { GlobalConfigurationService } from '../../../modules/client-api/services/global-configuration.service';
import { InputTextModule } from 'primeng/inputtext';
import { ToolbarModule } from 'primeng/toolbar';
import { ButtonModule } from 'primeng/button';
import { GlobalConfigurationEditModel } from '../../../modules/client-api/models/global-configuration-edit-model';

@Component({
  selector: 'app-global-configuration-edit',
  templateUrl: './global-configuration-edit.component.html',
  styleUrls: ['./global-configuration-edit.component.css'],
  imports: [DialogModule, ReactiveFormsModule, InputTextModule, ToolbarModule, ButtonModule],
  standalone: true
})
export class GlobalConfigurationEditComponent implements OnInit {
  @Output() onClosedEvent = new EventEmitter<void>();

  showDialog: boolean = true;
  formGroup: FormGroup = new FormGroup<any>({
    screenPollIntervalInMinutes: new FormControl(1, [Validators.required]),
    idleTimeThresholdMinutes: new FormControl(5, [Validators.required]),
    noActivityThresholdInMinutes: new FormControl(3, [Validators.required])
  });

  constructor(private _globalConfigurationService: GlobalConfigurationService) {}

  ngOnInit(): void {
    this._globalConfigurationService.GetGlobalConfigurationSettings().subscribe((settings) => {
      this.formGroup.setValue(settings);
    });
  }

  onHideHandler() {
    this.onClosedEvent.emit();
  }

  onSaveClickHandler() {
    let model: GlobalConfigurationEditModel = this.formGroup.value;
    this._globalConfigurationService.UpdateGlobalConfigurationSettings(model).subscribe(() => {
      this.onClosedEvent.emit();
    });
  }
}
