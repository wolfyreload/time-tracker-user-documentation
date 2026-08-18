import { CommonModule } from '@angular/common';
import { NgModule } from '@angular/core';
import { TableModule } from '@openng/optimus-ui/table';
import { ToggleSwitchModule } from '@openng/optimus-ui/toggleswitch';
import { FormsModule } from '@angular/forms';
import { SelectModule } from '@openng/optimus-ui/select';
import { MultiSelectModule } from '@openng/optimus-ui/multiselect';
import { ButtonModule } from '@openng/optimus-ui/button';
import { InputTextModule } from '@openng/optimus-ui/inputtext';
import { FormWrapperComponent } from './form-wrapper.component';
import { ToolbarModule } from '@openng/optimus-ui/toolbar';
import { NgSelectModule } from '@ng-select/ng-select';
import { TextareaModule } from '@openng/optimus-ui/textarea';

@NgModule({
  imports: [
    CommonModule,
    TableModule,
    ToggleSwitchModule,
    FormsModule,
    SelectModule,
    MultiSelectModule,
    ButtonModule,
    InputTextModule,
    ToolbarModule,
    NgSelectModule,
    TextareaModule
  ],
  declarations: [FormWrapperComponent],
  exports: [FormWrapperComponent]
})
export class FormWrapperModule {}
