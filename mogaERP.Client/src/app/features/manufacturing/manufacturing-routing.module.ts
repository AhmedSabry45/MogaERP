import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { SetupComponent } from './setup/setup.component';
import { ProductionOrderComponent } from './production-order/production-order.component';
import { ManufacturingOperationsComponent } from './manufacturing-operations/manufacturing-operations.component';

const routes: Routes = [
  {
    path: 'setup',
    component: SetupComponent,
  },
  {
    path: 'production-order',
    component: ProductionOrderComponent,
  },
  {
    path: 'operations',
    component: ManufacturingOperationsComponent,
  },
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule],
})
export class ManufacturingRoutingModule {}
