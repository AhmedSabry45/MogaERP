import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';

import { ProjectsRoutingModule } from './projects-routing-module';
import { TableUtilityComponent } from '../../shared/table-utility/table-utility.component';
import { ProjectsManagementComponent } from './project-management/project-management.component';
import { NgSelectModule } from '@ng-select/ng-select';
import { SharedModule } from '../../shared/shared.module';
import { DmProjectsComponent } from './dm-projects/dm-projects.component';
import { TableFilterComponent } from "../../shared/table-filter/table-filter.component";

@NgModule({
  declarations: [ProjectsManagementComponent , DmProjectsComponent],
  imports: [
    CommonModule,
    ProjectsRoutingModule,
    SharedModule,
    TableUtilityComponent,
    NgSelectModule,
    TableFilterComponent
],
})
export class ProjectsModule {}
