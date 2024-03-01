import { CommonModule } from '@angular/common';
import { NgModule } from '@angular/core';
import { TableModule } from 'primeng/table';
import { InputSwitchModule } from 'primeng/inputswitch';
import { FormsModule } from '@angular/forms';
import { DropdownModule } from 'primeng/dropdown';
import { MultiSelectModule } from 'primeng/multiselect';
import { ButtonModule } from 'primeng/button';
import { InputTextModule } from 'primeng/inputtext';
import { FormWrapperComponent } from './form-wrapper.component';
import { ToolbarModule } from 'primeng/toolbar';
import { NgSelectModule } from '@ng-select/ng-select';
import { InputTextareaModule } from "primeng/inputtextarea";

@NgModule({
  imports: [
    CommonModule,
    TableModule,
    InputSwitchModule,
    FormsModule,
    DropdownModule,
    MultiSelectModule,
    ButtonModule,
    InputTextModule,
    ToolbarModule,
    NgSelectModule,
    InputTextareaModule
  ],
  declarations: [FormWrapperComponent],
  exports: [FormWrapperComponent]
})
export class FormWrapperModule {}
