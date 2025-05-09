import { CommonModule } from '@angular/common';
import { NgModule } from '@angular/core';
import { TableModule } from 'primeng/table';
import { TableWrapperComponent } from './table-wrapper.component';
import { ToggleSwitchModule } from 'primeng/toggleswitch';
import { FormsModule } from '@angular/forms';
import { SelectModule } from 'primeng/select';
import { MultiSelectModule } from 'primeng/multiselect';
import { ButtonModule } from 'primeng/button';
import { InputTextModule } from 'primeng/inputtext';
import { ToolbarModule } from 'primeng/toolbar';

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
    ToolbarModule
  ],
  declarations: [TableWrapperComponent],
  exports: [TableWrapperComponent]
})
export class TableWrapperModule {}
