import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';

import { TaskMangmentRoutingModule } from './task-mangment-routing.module';
import { TasksComponent } from './tasks/tasks.component';
import { FormsModule } from '@angular/forms';
import { SharedModule } from '../../shared/shared.module';
import { TableUtilityComponent } from "../../shared/table-utility/table-utility.component";
import { TableFilterComponent } from "../../shared/table-filter/table-filter.component";


@NgModule({
  declarations: [
    TasksComponent
  ],
  imports: [
    CommonModule,
    TaskMangmentRoutingModule,
    FormsModule,
    SharedModule,
    TableUtilityComponent,
    TableFilterComponent
]
})
export class TaskMangmentModule { }
