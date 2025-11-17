import { HrService } from './../../../core/services/hr.service';
import { Component } from '@angular/core';
import { ReportsService } from '../../../core/services/reports.service';
import { FinanceService } from '../../../core/services/finance.service';
import { DailyEntry } from '../../../core/models/fin-tree/entries';
import { MessageService } from 'primeng/api';
import { forkJoin, Subscription } from 'rxjs';
import { Banks } from '../../../core/models/system-settings/banks';
import { Form, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Customers } from '../../../core/models/system-settings/customers';
import { SysSettingsService } from '../../../core/services/sys-settings.service';
import { PurchaseService } from '../../../core/services/purchase.service';
import { InventoryService } from '../../../core/services/inventory.service';
import { SalesService } from '../../../core/services/sales.service';
import { Store } from '../../../core/models/system-settings/stores';
import html2pdf from 'html2pdf.js';
import { PdfService } from '../../../core/services/pdf.service';
declare var bootstrap: any;
import * as Highcharts from 'highcharts';

@Component({
  selector: 'app-reports-managmanet',
  templateUrl: './reports-managmanet.component.html',
  styleUrl: './reports-managmanet.component.css',
  providers: [MessageService],
})
export class ReportsManagmanetComponent {}
