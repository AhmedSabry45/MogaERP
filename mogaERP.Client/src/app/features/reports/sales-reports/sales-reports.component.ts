import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { ReportsService } from '../../../core/services/reports.service';
import { MessageService } from 'primeng/api';
import { PdfService } from '../../../core/services/pdf.service';
import { forkJoin } from 'rxjs';
import { SalesService } from '../../../core/services/sales.service';
import { SysSettingsService } from '../../../core/services/sys-settings.service';
import { FinanceService } from '../../../core/services/finance.service';
declare var bootstrap: any;
import * as Highcharts from 'highcharts';

@Component({
  selector: 'app-sales-reports',
  templateUrl: './sales-reports.component.html',
  styleUrl: './sales-reports.component.css',
})
export class SalesReportsComponent implements OnInit {
  invoiceFilterForm!: FormGroup;
  mostSellingItemsForm!: FormGroup;
  //
  expandedIndex: number | null = null;
  //
  overDueCustomersForm!: FormGroup;
  overDueCustomers: any[] = [];
  invoices: any[] = [];
  filteratedInvoices: any[] = [];
  filteredNewCustomers: any[] = [];
  customers: any[] = [];
  suppliers: any[] = [];
  allRevenueTypes: any[] = [];
  mostSellingItems!: any;
  isLoadingCustomers: boolean = false;
  constructor(
    private fb: FormBuilder,
    private reportService: ReportsService,
    private salesService: SalesService,
    private sysService: SysSettingsService,
    private financeService: FinanceService,
    private messageService: MessageService,
    private pdfService: PdfService
  ) {
    this.invoiceFilterForm = this.fb.group({
      fromDate: [null, Validators.required],
      toDate: [null, Validators.required],
      customerId: [''],
    });
    this.mostSellingItemsForm = this.fb.group({
      fromDate: [null, Validators.required],
      toDate: [null, Validators.required],
    });
    this.overDueCustomersForm = this.fb.group({
      fromDate: [null, Validators.required],
      toDate: [null, Validators.required],
    });
  }
  ngOnInit(): void {
    this.isLoadingCustomers = true;
    this.sysService.getCustomers(1, 10000, '').subscribe({
      next: (res: any) => {
        this.customers = res.result.data;
        this.isLoadingCustomers = false;
        this.filterNewCustomers();
      },
      error: (err: any) => {
        this.isLoadingCustomers = false;
        this.messageService.add({
          severity: 'error',
          summary: 'Error',
          detail: err.error.message,
        });
      },
    });
  }

  applyInvoiceFilter() {
    const { fromDate, toDate, customerId } = this.invoiceFilterForm.value;
    console.log(this.invoices);
    this.filteratedInvoices = this.invoices.filter((p) => {
      const date = new Date(p.invoiceDate);
      const from = fromDate ? new Date(fromDate) : null;
      const to = toDate ? new Date(toDate) : null;
      const isDeleted = !p.isDeleted;
      const dateInRange = (!from || date >= from) && (!to || date <= to);

      const customerMatch =
        !customerId ||
        p.customerId === +customerId ||
        p.targetId === +customerId;

      return dateInRange && customerMatch && isDeleted;
    });

    console.log('Filtered Invoices:', this.filteratedInvoices);

    const modal = new bootstrap.Modal(
      document.getElementById('invoiceReportModal')!
    );
    modal.show();
  }

  getMostSellingItems() {
    const { fromDate, toDate } = this.mostSellingItemsForm.value;
    this.reportService.getMostSellingItems(fromDate, toDate).subscribe({
      next: (res: any) => {
        this.mostSellingItems = res.result || [];
        console.log('Most Selling Items', this.mostSellingItems);

        setTimeout(() => this.renderMostSellingItemsChart(), 300);
      },
      error: () => {
        this.messageService.add({
          severity: 'error',
          summary: 'خطأ',
          detail: 'حدث خطأ أثناء تحميل تقرير الأصناف الأكثر مبيعًا',
        });
      },
    });
  }

  getOverDueCustomers() {
    const { fromDate, toDate } = this.overDueCustomersForm.value;

    this.reportService.getOverDueCustomers(fromDate, toDate).subscribe({
      next: (res: any) => {
        if (res.isSuccess && res.result?.data?.length) {
          this.overDueCustomers = res.result.data.map((c: any) => ({
            ...c,
            showDetails: false,
          }));
        } else {
          this.overDueCustomers = [];
        }
      },
      error: () => {
        this.messageService.add({
          severity: 'error',
          summary: 'خطأ',
          detail: 'حدث خطأ أثناء تحميل تقرير العملاء المتأخرين',
        });
      },
    });
  }

  toggleDetails(index: number) {
    this.expandedIndex = this.expandedIndex === index ? null : index;
  }

  get overDueTotals() {
    if (!this.overDueCustomers?.length) {
      return {
        totalInvoices: 0,
        totalAmount: 0,
        totalCustomers: 0,
        averageDelay: 0,
      };
    }

    const totalInvoices = this.overDueCustomers.reduce(
      (acc, c) => acc + (c.totalInvoices || 0),
      0
    );

    const totalAmount = this.overDueCustomers.reduce(
      (acc, c) => acc + (c.totalDueAmount || 0),
      0
    );

    const totalDelayDays = this.overDueCustomers.reduce(
      (acc, c) =>
        acc +
        (c.invoices?.reduce(
          (sum: number, inv: any) => sum + (inv.daysDelayed || 0),
          0
        ) || 0),
      0
    );

    const totalCustomers = this.overDueCustomers.length;

    const averageDelay =
      totalCustomers > 0 ? totalDelayDays / totalCustomers : 0;

    return {
      totalInvoices,
      totalAmount,
      totalCustomers,
      averageDelay,
    };
  }

  downloadPdf() {
    this.pdfService.downloadActiveReport();
  }
  resetFilters() {
    this.overDueCustomersForm.reset();
  }
  openReport(report: any) {
    this.loadReportData(report.key);
  }
  loadReportData(reportKey: string) {
    switch (reportKey) {
      case 'invoiceFilter':
      case 'newCustomers':
      case 'commissions':
      case 'topProducts':
      case 'lateCustomers':
      case 'salesReps':
        this.loadSalesData();
        this.loadCustomersAndSuppliers();
        this.filterNewCustomers();
        break;
      default:
        console.warn('No data loader defined for', reportKey);
    }
  }
  loadSalesData() {
    forkJoin({
      invoices: this.salesService.getAllInvoices(1, 1000, ''),
    }).subscribe({
      next: (res: any) => {
        this.invoices = res.invoices.result.data;
        console.log('Invoices : ', this.invoices);
        console.log(res);
      },
      error: () => {
        this.messageService.add({
          severity: 'error',
          summary: 'Error',
          detail: 'Error loading data',
        });
      },
    });
  }
  loadCustomersAndSuppliers() {
    forkJoin({
      customers: this.sysService.getCustomers(1, 10000, ''),
      suppliers: this.sysService.getAllProviders(1, 10000, ''),
      revenueTypes: this.financeService.getAllAccounts(),
    }).subscribe({
      next: (res: any) => {
        this.customers = res.customers.result.data;
        this.suppliers = res.suppliers.result.data;
        this.allRevenueTypes = res.revenueTypes.result.filter(
          (a: any) => a.parentAccountName == 'الإيرادات'
        );
        console.log('Rev Types', this.allRevenueTypes);

        console.log('Customers & Suppliers loaded');
      },
      error: () => {
        this.messageService.add({
          severity: 'error',
          summary: 'Error',
          detail: 'Error loading customers/suppliers',
        });
      },
    });
  }
  filterNewCustomers() {
    if (!this.customers || this.customers.length === 0) {
      console.log('No customers data available');
      this.filteredNewCustomers = [];
      return;
    }

    const today = new Date();
    const fourteenDaysAgo = new Date();
    fourteenDaysAgo.setDate(today.getDate() - 14);

    this.filteredNewCustomers = this.customers.filter((c) => {
      if (!c.createdOn) return false;

      const created = new Date(c.createdOn);

      if (isNaN(created.getTime())) {
        console.log('Invalid date:', c.createdOn, 'for customer:', c.name);
        return false;
      }

      return created.getFullYear() > 2000 && created >= fourteenDaysAgo;
    });

    console.log('All Customers:', this.customers);
    console.log('Filtered New Customers:', this.filteredNewCustomers);
    console.log('Filter Date Range:', fourteenDaysAgo, 'to', today);
  }

  renderMostSellingItemsChart() {
    if (!this.mostSellingItems?.length) return;

    const mainColor = getComputedStyle(document.documentElement)
      .getPropertyValue('--main-color')
      .trim();
    const textColor = this.getCssVariable('--text-color-2');

    const categories = this.mostSellingItems.map((x: any) => x.itemName);
    const data = this.mostSellingItems.map((x: any) => x.totalSales);

    Highcharts.chart('mostSellingItemsChart', {
      chart: {
        type: 'bar',
        backgroundColor: 'transparent',
        style: { fontFamily: 'Tajawal' },
      },
      title: {
        text: 'الأصناف الأعلى مبيعًا (حسب إجمالي المبيعات)',
        style: { color: textColor },
      },
      xAxis: {
        categories,
        title: { text: 'الصنف' },
        labels: { style: { color: textColor } },
      },
      yAxis: {
        title: { text: 'إجمالي المبيعات (ج.م)' },
        labels: { style: { color: textColor } },
      },
      tooltip: { valueSuffix: ' ج.م' },
      series: [
        {
          type: 'bar',
          name: 'إجمالي المبيعات',
          data,
          colorByPoint: true,
          colors: [mainColor, '#36A2EB', '#FFCE56', '#4BC0C0', '#9966FF'],
        },
      ],
      legend: { enabled: false },
      credits: { enabled: false },
    } as Highcharts.Options);
  }
  getCssVariable(name: string): string {
    const root =
      document.querySelector('.dark-theme') || document.documentElement;
    return getComputedStyle(root).getPropertyValue(name).trim();
  }
  //
  resetinvoiceFilter() {
    this.invoiceFilterForm.reset();
  }
  resetMostSellingItemsFilter() {
    this.invoiceFilterForm.reset();
  }
}
