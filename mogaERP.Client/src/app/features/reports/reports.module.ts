import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';

import { ReportsRoutingModule } from './reports-routing.module';
import { ReportsManagmanetComponent } from './reports-managmanet/reports-managmanet.component';
import { SharedModule } from '../../shared/shared.module';
import { GeneralReportsComponent } from './general-reports/general-reports.component';
import { FinanceReportsComponent } from './finance-reports/finance-reports.component';
import { HrReportsComponent } from './hr-reports/hr-reports.component';
import { PurchasesReportsComponent } from './purchases-reports/purchases-reports.component';
import { SalesReportsComponent } from './sales-reports/sales-reports.component';
import { InventoryReportsComponent } from './inventory-reports/inventory-reports.component';
import { ManufacturingReportsComponent } from './manufacturing-reports/manufacturing-reports.component';


@NgModule({
  declarations: [
    ReportsManagmanetComponent,
    GeneralReportsComponent,
    FinanceReportsComponent,
    HrReportsComponent,
    PurchasesReportsComponent,
    SalesReportsComponent,
    InventoryReportsComponent,
    ManufacturingReportsComponent
  ],
  imports: [
    CommonModule,
    SharedModule,
    ReportsRoutingModule
  ]
})
export class ReportsModule { }
