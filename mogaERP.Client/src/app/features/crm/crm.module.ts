import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';

import { CrmRoutingModule } from './crm-routing.module';
import { LeadsComponent } from './leads/leads.component';
import { SharedModule } from '../../shared/shared.module';
import { TableUtilityComponent } from '../../shared/table-utility/table-utility.component';
import { MeetingsComponent } from './activities/meetings/meetings.component';
import { FollowUpComponent } from './activities/follow-up/follow-up.component';
import { CallsComponent } from './activities/calls/calls.component';
import { TableFilterComponent } from "../../shared/table-filter/table-filter.component";
import { TooltipModule } from 'primeng/tooltip';

@NgModule({
  declarations: [
    LeadsComponent,
    MeetingsComponent,
    FollowUpComponent,
    CallsComponent
  ],
  imports: [
    CommonModule,
    CrmRoutingModule,
    SharedModule,
    TableUtilityComponent,
    TableFilterComponent,
    TableUtilityComponent,
    TooltipModule,
  ]
})
export class CrmModule { }
