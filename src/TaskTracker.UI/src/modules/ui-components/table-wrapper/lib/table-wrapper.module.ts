import { CommonModule } from '@angular/common';
import { NgModule } from '@angular/core';
import { TableModule } from 'primeng/table';
import { TableWrapperComponent } from './table-wrapper.component';
import { InputSwitchModule } from 'primeng/inputswitch';
import { FormsModule } from '@angular/forms';
import { DropdownModule } from 'primeng/dropdown';
import { MultiSelectModule } from 'primeng/multiselect';
import { ButtonModule } from 'primeng/button';
import { InputTextModule } from 'primeng/inputtext';
import { ToolbarModule } from 'primeng/toolbar';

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
    ToolbarModule
  ],
  declarations: [TableWrapperComponent],
  exports: [TableWrapperComponent]
})
export class TableWrapperModule {}
