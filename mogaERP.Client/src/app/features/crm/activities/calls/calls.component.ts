import { Call } from '../../../../core/models/crm/call';
import { Component, EventEmitter, Output } from '@angular/core';
import { FormBuilder, FormGroup } from '@angular/forms';
import { MessageService } from 'primeng/api';
import { CrmService } from '../../../../core/services/crm.service';
declare var bootstrap : any;
@Component({
  selector: 'app-calls',
  templateUrl: './calls.component.html',
  styleUrl: './calls.component.css',
  providers:[MessageService]
})
export class CallsComponent {
  userName: string = '';
  get today(): string {
    const date = new Date();
    const dateStr = date.toLocaleDateString('ar-EG', {
      weekday: 'long',
      year: 'numeric',
      month: 'long',
      day: 'numeric'
    });
    const timeStr = date.toLocaleTimeString('ar-EG', {
      hour: 'numeric',
      minute: '2-digit',
      hour12: true
    });
    return `${dateStr} - الساعة ${timeStr}`;
  }
  //
  isEditMode: boolean = false;
  currentCallId: number | null = null;
  isFilter: boolean = false;
  //
  calls: Call[] = [];

  // pagination state
  pageSize: number = 16;
  totalCount: number = 100;
  currentPage: number = 1;

  searchTerm: string = '';
  //
  callForm!: FormGroup;
  //
  callData: any;
  //filter
  filtercalls: any[] = [];
  filterForm!: FormGroup;
  filtersConfig: any[] = [];
  @Output() filtersChanged = new EventEmitter<any>();
  isFilterOpen: boolean = false;
  private filtersInitialized = false;

  constructor(private fb: FormBuilder , private crmService : CrmService , private messageService : MessageService){}
  ngOnInit(): void {
    this.loadCalls();
    this.filterForm = this.fb.group({});
    this.filterForm.valueChanges.subscribe(values => {
    this.filtersChanged.emit(values);
});
  }
    loadCalls(){
      this.crmService.getAllCalls(this.currentPage , this.pageSize , this.searchTerm).subscribe({
        next: (res) => {
          this.calls = res.result;
          this.totalCount = res.result.length;
          console.log(this.calls);
             if (!this.filtersInitialized) {
          const relatedToTypes = Array.from(new Set(this.calls.map((t: { relatedToType: any; }) => t?.relatedToType).filter(Boolean)));
          this.filtersConfig = [
            { key: 'relatedToType', type: 'select', label: 'نوع المكالمة', options: relatedToTypes.map(s => ({ name: s, value: s })) },
          ];

          this.filtersConfig.forEach(f => {
            if (!this.filterForm.contains(f.key)) {
              this.filterForm.addControl(f.key, this.fb.control(''));
            }
          });

          this.filtersInitialized = true;
        }
        },
        error: (err) => {
          this.messageService.add({ severity: 'error', summary: 'خطأ', detail: err.error.message });
        }
      })
    }
    trackByCall(index : number , call : Call){
      return call.id;
    }
    addCall(){

    }
    editCall(id : number){}
    deleteCall(id : number){}
    // Helpers
    getStatusDotClass(status : string){
      switch(status){
        case 'Completed':
          return 'bg-success';
        case 'Canceled':
          return 'bg-danger';
        case 'Scheduled':
          return 'bg-warning';
        default:
          return 'bg-secondary';
      }
    }
    getStatusName(status : string){
      switch(status){
        case 'Completed':
          return 'تم الانتهاء';
        case 'Canceled':
          return 'تم الالغاء';
        case 'Scheduled':
          return 'قيد الانتظار';
        default:
          return 'غير معروف';
      }
    }
    // Pagination
    goToPage(page: number) {
      this.currentPage = page;
      this.loadCalls();
    }
    get math() {
      return Math;
    }
    search() {
      this.currentPage = 1;
      this.loadCalls();
    }

     //filter

applyLocalFilters(filters: { [key: string]: any }) {
  this.filtercalls = this.calls.filter((call: any) => {
    let matches = true;

    if (filters['relatedToType']) {
      matches = matches && call.relatedToType === filters['relatedToType'];
    }
    return matches;
  });
}
toggleFilter() {
  this.isFilterOpen = !this.isFilterOpen;
}
}
