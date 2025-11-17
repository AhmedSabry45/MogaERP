import { ProjectsManagementComponent } from './project-management/project-management.component';
import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { DmProjectsComponent } from './dm-projects/dm-projects.component';

const routes: Routes = [
  {
    path: 'project-managment',
    component: ProjectsManagementComponent,
  },
  {
    path: 'campaigns',
    component: DmProjectsComponent,
  },
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule],
})
export class ProjectsRoutingModule {}
