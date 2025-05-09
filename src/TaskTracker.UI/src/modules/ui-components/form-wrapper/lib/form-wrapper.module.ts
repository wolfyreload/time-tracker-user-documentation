import { CommonModule } from '@angular/common';
import { NgModule } from '@angular/core';
import { TableModule } from 'primeng/table';
import { ToggleSwitchModule } from 'primeng/toggleswitch';
import { FormsModule } from '@angular/forms';
import { SelectModule } from 'primeng/select';
import { MultiSelectModule } from 'primeng/multiselect';
import { ButtonModule } from 'primeng/button';
import { InputTextModule } from 'primeng/inputtext';
import { FormWrapperComponent } from './form-wrapper.component';
import { ToolbarModule } from 'primeng/toolbar';
import { NgSelectModule } from '@ng-select/ng-select';
import { TextareaModule } from 'primeng/textarea';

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
