import { Component, EventEmitter, Output } from '@angular/core';
import { FollowUp } from '../../../../core/models/crm/follow-up';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { CrmService } from '../../../../core/services/crm.service';
import { MessageService } from 'primeng/api';
declare var bootstrap: any;
@Component({
  selector: 'app-follow-up',
  templateUrl: './follow-up.component.html',
  styleUrl: './follow-up.component.css',
  providers:[MessageService]
})
export class FollowUpComponent {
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
  currentFollowUpId: number | null = null;
  isFilter: boolean = false;
  //
  followUps: FollowUp[] = [];
  users: any[] = [];

  // pagination state
  pageSize: number = 16;
  totalCount: number = 100;
  currentPage: number = 1;

  searchTerm: string = '';
  //
  followUpForm!: FormGroup;
  //
  followUpData: any;
  //filter
  filterfollowUps: any[] = [];
  filterForm!: FormGroup;
  filtersConfig: any[] = [];
  @Output() filtersChanged = new EventEmitter<any>();
  isFilterOpen: boolean = false;
  private filtersInitialized = false;
  constructor(private fb: FormBuilder , private crmService : CrmService , private messageService : MessageService){}
  ngOnInit(): void {
    this.loadFollowUps();
    this.filterForm = this.fb.group({});
    this.filterForm.valueChanges.subscribe(values => {
    this.filtersChanged.emit(values);
});
  }
  loadFollowUps(){
    this.crmService.getAllFollowUps(this.currentPage , this.pageSize , this.searchTerm).subscribe({
      next: (res) => {
        this.followUps = res.result;
        this.totalCount = res.result.length;
        console.log(this.followUps);
           if (!this.filtersInitialized) {
          const nextActions = Array.from(new Set(this.followUps.map((t: { nextAction: any; }) => t?.nextAction).filter(Boolean)));
          const statuses = Array.from(new Set(this.followUps.map((t: { status: any; }) => t?.status).filter(Boolean)));

          this.filtersConfig = [
            { key: 'nextAction', type: 'select', label: 'العملية القادمة', options: nextActions.map(s => ({ name: s, value: s })) },
            {
              key: 'status', type: 'select', label: 'الحالة', options: statuses.map(p => ({
                name: p === 'Scheduled' ? 'قيد الانتظار' : p,
                value: p
              }))
            },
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
  trackByFollowUp(index : number , followUp : FollowUp){
    return followUp.id;
  }
  addFollowUp(){

  }
  editFollowUp(id : number){}
  deleteFollowUp(id : number){}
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
    this.loadFollowUps();
  }
  get math() {
    return Math;
  }
  search() {
    this.currentPage = 1;
    this.loadFollowUps();
  }
   //filter

applyLocalFilters(filters: { [key: string]: any }) {
  this.filterfollowUps = this.followUps.filter((followUp: any) => {
    let matches = true;

    if (filters['nextAction']) {
      matches = matches && followUp.nextAction === filters['nextAction'];
    }
    if (filters['status']) {
      matches = matches && followUp.status === filters['status'];
    }

    return matches;
  });
}
toggleFilter() {
  this.isFilterOpen = !this.isFilterOpen;
}
}
