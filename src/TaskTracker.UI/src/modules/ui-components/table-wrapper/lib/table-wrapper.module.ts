import { CommonModule } from '@angular/common';
import { NgModule } from '@angular/core';
import { TableModule } from '@openng/optimus-ui/table';
import { TableWrapperComponent } from './table-wrapper.component';
import { ToggleSwitchModule } from '@openng/optimus-ui/toggleswitch';
import { FormsModule } from '@angular/forms';
import { SelectModule } from '@openng/optimus-ui/select';
import { MultiSelectModule } from '@openng/optimus-ui/multiselect';
import { ButtonModule } from '@openng/optimus-ui/button';
import { InputTextModule } from '@openng/optimus-ui/inputtext';
import { ToolbarModule } from '@openng/optimus-ui/toolbar';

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
