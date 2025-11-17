import { Component } from '@angular/core';
import { MessageService } from 'primeng/api';
import { ManufacturingService } from '../../../core/services/manufacturing.service';
@Component({
  selector: 'app-manufacturing-operations',
  templateUrl: './manufacturing-operations.component.html',
  styleUrl: './manufacturing-operations.component.css',
  providers: [MessageService],
})
export class ManufacturingOperationsComponent {
  userName: string = '';
  get today(): string {
    const date = new Date();
    const dateStr = date.toLocaleDateString('ar-EG', {
      weekday: 'long',
      year: 'numeric',
      month: 'long',
      day: 'numeric',
    });
    const timeStr = date.toLocaleTimeString('ar-EG', {
      hour: 'numeric',
      minute: '2-digit',
      hour12: true,
    });
    return `${dateStr} - الساعة ${timeStr}`;
  }
  //
  operations!: any;
  // pagination state
  pageSize: number = 16;
  totalCount: number = 100;
  currentPage: number = 1;
  searchTerm: string = '';
  //
  constructor(
    private manufacturingService: ManufacturingService,
    private toastService: MessageService
  ) {}
  ngOnInit(): void {
    this.loadOperations();
  }
  loadOperations() {
    this.manufacturingService.getAllOperations().subscribe({
      next: (res) => {
        this.operations = res;
        // this.totalCount = res.result.totalCount;
        console.log('operations', this.operations);
      },
      error: (err) => {
        console.log(err);
      },
    });
  }
  trackByOperation(index: number, operation: any): number {
    return operation.id;
  }
  search() {
    this.loadOperations();
  }
  completeOperation(orderId: number, operationId: number) {
    this.manufacturingService
      .completeOperation(orderId, operationId)
      .subscribe({
        next: (res) => {
          this.loadOperations();
          this.toastService.add({
            severity: 'success',
            summary: 'تم الإضافة بنجاح',
            detail: 'تم إضافة المنتج بنجاح',
          });
        },
        error: (err) => {
          console.error('فشل الإضافة:', err);
        },
      });
  }
}
