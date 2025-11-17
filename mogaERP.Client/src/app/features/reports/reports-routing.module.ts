import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { ReportsManagmanetComponent } from './reports-managmanet/reports-managmanet.component';

const routes: Routes = [
  {
    path: '',
    component: ReportsManagmanetComponent
  }
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class ReportsRoutingModule { }
