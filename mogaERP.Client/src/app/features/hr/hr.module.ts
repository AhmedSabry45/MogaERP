import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';

import { HrRoutingModule } from './hr-routing.module';
import { EmployeesComponent } from './employees/employees.component';
import { DepartmentsComponent } from './departments/departments.component';
import { JobLevelsComponent } from './job-levels/job-levels.component';
import { JobCategoriesComponent } from './job-categories/job-categories.component';
import { JobsComponent } from './jobs/jobs.component';
import { SharedModule } from '../../shared/shared.module';
import { AddEmployeeComponent } from './add-employee/add-employee.component';
import { TableUtilityComponent } from '../../shared/table-utility/table-utility.component';
import { TableFilterComponent } from "../../shared/table-filter/table-filter.component";
import { VacationComponent } from './vacation/vacation.component';
import { PunishmentComponent } from './punishment/punishment.component';
import { AttendanceComponent } from './attendance/attendance.component';
import { MessageService } from 'primeng/api';


@NgModule({
  declarations: [
    EmployeesComponent,
    DepartmentsComponent,
    JobLevelsComponent,
    JobCategoriesComponent,
    JobsComponent,
    AddEmployeeComponent,
    VacationComponent,
    PunishmentComponent,
    AttendanceComponent
  ],
  imports: [
    CommonModule,
    HrRoutingModule,
    SharedModule,
    TableUtilityComponent,
    TableFilterComponent
  ],
  providers: [MessageService]
})
export class HrModule { }
