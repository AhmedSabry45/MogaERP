import { Component } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { ReportsService } from '../../../core/services/reports.service';
import { MessageService } from 'primeng/api';
import { SysSettingsService } from '../../../core/services/sys-settings.service';
import { PdfService } from '../../../core/services/pdf.service';

declare var bootstrap: any;

@Component({
  selector: 'app-manufacturing-reports',
  templateUrl: './manufacturing-reports.component.html',
  styleUrl: './manufacturing-reports.component.css',
})
export class ManufacturingReportsComponent {
  // Forms
  manufacturingOrdersForm!: FormGroup;
  materialConsumptionForm!: FormGroup;
  manufacturingOperationsForm!: FormGroup;
  manufacturingOrderCostForm!: FormGroup;
  materialUsageCostForm!: FormGroup;
  manufacturingWasteItemsForm!: FormGroup;
  // Data
  stores: any[] = [];
  manufacturingOrdersData: any[] = [];
  materialConsumptionData: any[] = [];
  manufacturingOperationsData: any[] = [];
  manufacturingCostData: any[] = [];
  materialUsageCostData: any[] = [];
  manufacturingWasteItemsData: any[] = [];
  constructor(
    private reportService: ReportsService,
    private messageService: MessageService,
    private sysService: SysSettingsService,
    private pdfService: PdfService,
    private fb: FormBuilder
  ) {
    this.manufacturingOrdersForm = this.fb.group({
      fromDate: [null, Validators.required],
      toDate: [null, Validators.required],
    });

    this.materialConsumptionForm = this.fb.group({
      storeId: ['', Validators.required],
      fromDate: [null, Validators.required],
      toDate: [null, Validators.required],
    });
    this.manufacturingOperationsForm = this.fb.group({
      fromDate: [null, Validators.required],
      toDate: [null, Validators.required],
    });
    this.manufacturingOrderCostForm = this.fb.group({
      fromDate: [null, Validators.required],
      toDate: [null, Validators.required],
    });
    this.materialUsageCostForm = this.fb.group({
      fromDate: [null, Validators.required],
      toDate: [null, Validators.required],
    });
    this.manufacturingWasteItemsForm = this.fb.group({
      fromDate: [null, Validators.required],
      toDate: [null, Validators.required],
    });
  }
  loadInventoryData() {
    this.sysService.getAllStores('').subscribe({
      next: (res: any) => {
        this.stores = res.result;
        console.log('Stores loaded:', this.stores);
      },
      error: () => {
        this.messageService.add({
          severity: 'error',
          summary: 'خطأ',
          detail: 'حدث خطأ أثناء تحميل بيانات المخازن',
        });
      },
    });
  }

  getManufacturingOrders() {
    const { fromDate, toDate } = this.manufacturingOrdersForm.value;

    this.reportService.getManufacturingOrders(fromDate, toDate).subscribe({
      next: (res: any[]) => {
        this.manufacturingOrdersData = res || [];
        console.log('Manufacturing Orders:', this.manufacturingOrdersData);

        const filterModalEl = document.getElementById(
          'manufacturingOrdersFilter'
        );
        const filterModal = bootstrap.Modal.getInstance(filterModalEl);
        filterModal?.hide();

        new bootstrap.Modal(
          document.getElementById('manufacturingOrdersResultsModal')!
        ).show();
      },
      error: () => {
        this.messageService.add({
          severity: 'error',
          summary: 'خطأ',
          detail: 'فشل تحميل تقرير أوامر التشغيل',
        });
      },
    });
  }

  getMaterialConsumptionReport() {
    const { storeId, fromDate, toDate } = this.materialConsumptionForm.value;

    if (!storeId) {
      this.messageService.add({
        severity: 'warn',
        summary: 'تنبيه',
        detail: 'يرجى اختيار المخزن',
      });
      return;
    }

    this.reportService
      .getMaterialConsumption(storeId, fromDate, toDate)
      .subscribe({
        next: (res: any[]) => {
          this.materialConsumptionData = res
            .map((order) =>
              order.materials.map((m: any) => ({
                orderNumber: order.orderNumber,
                productName: order.productName,
                storeName: order.storeName,
                ...m,
              }))
            )
            .flat();

          console.log('Material Consumption:', this.materialConsumptionData);

          const filterModalEl = document.getElementById(
            'materialConsumptionFilter'
          );
          const filterModal = bootstrap.Modal.getInstance(filterModalEl);
          filterModal?.hide();

          const resultsModalEl = document.getElementById(
            'materialConsumptionResultsModal'
          );
          const resultsModal = new bootstrap.Modal(resultsModalEl, {
            backdrop: 'static',
            keyboard: false,
          });
          resultsModal.show();
        },
        error: () => {
          this.messageService.add({
            severity: 'error',
            summary: 'خطأ',
            detail: 'فشل تحميل تقرير استهلاك المواد',
          });
        },
      });
  }

  getManufacturingOperations() {
    const { fromDate, toDate } = this.manufacturingOperationsForm.value;

    this.reportService.getManufacturingOperations(fromDate, toDate).subscribe({
      next: (res: any[]) => {
        this.manufacturingOperationsData = res || [];
        console.log(
          'Manufacturing Operations:',
          this.manufacturingOperationsData
        );

        new bootstrap.Modal(
          document.getElementById('manufacturingOperationsResultsModal')!
        ).show();
      },
      error: () => {
        this.messageService.add({
          severity: 'error',
          summary: 'خطأ',
          detail: 'فشل تحميل تقرير العمليات التصنيعية',
        });
      },
    });
  }

  getManufacturingOrderCost() {
    const { fromDate, toDate } = this.manufacturingOrderCostForm.value;

    this.reportService.getManufacturingOrderCost(fromDate, toDate).subscribe({
      next: (res: any[]) => {
        this.manufacturingCostData = res || [];
        console.log('Manufacturing Order Cost:', this.manufacturingCostData);

        new bootstrap.Modal(
          document.getElementById('manufacturingOrderCostResultsModal')!
        ).show();
      },
      error: () => {
        this.messageService.add({
          severity: 'error',
          summary: 'خطأ',
          detail: 'فشل تحميل تقرير العمليات التصنيعية',
        });
      },
    });
  }

  getMaterialUsageCost() {
    const { fromDate, toDate } = this.materialUsageCostForm.value;

    this.reportService.getMaterialUsageCost(fromDate, toDate).subscribe({
      next: (res: any[]) => {
        this.materialUsageCostData = res || [];
        console.log('Material Usage Cost:', this.materialUsageCostData);

        new bootstrap.Modal(
          document.getElementById('materialUsageCostResultsModal')!
        ).show();
      },
      error: () => {
        this.messageService.add({
          severity: 'error',
          summary: 'خطأ',
          detail: 'فشل تحميل تقرير عمليات استخدام المواد',
        });
      },
    });
  }

  getMaterialLostCost() {
    const { fromDate, toDate } = this.manufacturingWasteItemsForm.value;

    this.reportService.getManufacturingWasteItems(fromDate, toDate).subscribe({
      next: (res: any[]) => {
        this.manufacturingWasteItemsData = res || [];
        console.log('Waste Items:', this.manufacturingWasteItemsData);

        new bootstrap.Modal(
          document.getElementById('manufacturingWasteItemsResultsModal')!
        ).show();
      },
      error: () => {
        this.messageService.add({
          severity: 'error',
          summary: 'خطأ',
          detail: 'فشل تحميل تقرير عمليات استخدام المواد',
        });
      },
    });
  }

  openReport(report: any) {
    this.loadReportData(report.key);
  }

  loadReportData(reportKey: string) {
    switch (reportKey) {
      case 'manufacturingOrders':
      case 'materialConsumption':
        this.loadInventoryData();
        break;

      default:
        console.warn('No loader implemented for:', reportKey);
    }
  }

  // Utilities
  downloadPdf() {
    this.pdfService.downloadActiveReport();
  }

  resetmanufacturingOrdersForm() {
    this.manufacturingOrdersForm.reset();
  }

  resetmaterialConsumptionForm() {
    this.materialConsumptionForm.reset();
  }

  resetManufacturingOperationsForm() {
    this.manufacturingOperationsForm.reset();
  }
  expandedIndex: number | null = null;

  toggleDetails(index: number) {
    this.expandedIndex = this.expandedIndex === index ? null : index;
  }
  getProgressClass(progress: number): string {
    if (progress >= 80) return 'text-success';
    if (progress >= 50) return 'text-warning';
    if (progress >= 20) return 'text-danger';
    return 'text-danger';
  }
  getStatus(op: any): { text: string; class: string } {
    switch (op.status) {
      case 'Completed':
        return { text: 'تم الانتهاء', class: 'text-success fw-bold' };
      case 'InProgress':
        return { text: 'قيد التنفيذ', class: 'text-primary fw-bold' };
      case 'Pending':
        return { text: 'قيد الانتظار', class: 'text-warning fw-bold' };
      case 'Cancelled':
        return { text: 'تم الالغاء', class: 'text-danger fw-bold' };
      default:
        return { text: 'غير معروف', class: 'text-secondary' };
    }
  }
}
