import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { LoginComponent } from './auth/login/login.component';
import { authGuard } from './core/guards/auth.guard';
import { DashboardComponent } from './features/dashboard/dashboard.component';

const routes: Routes = [
  { path: '', redirectTo: '/login', pathMatch: 'full' },
  { path: 'login', component: LoginComponent },
  {
    path: 'dashboard',
    component: DashboardComponent,
    canActivate: [authGuard],
  },
  {
    path: 'purchases',
    loadChildren: () =>
      import('./features/purchases/purchases.module').then(
        (m) => m.PurchasesModule
      ),
  },
  {
    path: 'inventory',
    loadChildren: () =>
      import('./features/inventory/inventory.module').then(
        (m) => m.InventoryModule
      ),
  },
  {
    path: 'sales',
    loadChildren: () =>
      import('./features/sales/sales.module').then((m) => m.SalesModule),
  },
  {
    path: 'manufacturing',
    loadChildren: () =>
      import('./features/manufacturing/manufacturing.module').then(
        (m) => m.ManufacturingModule
      ),
  },
  {
    path: 'fin-tree',
    loadChildren: () =>
      import('./features/fin-tree/fin-tree.module').then(
        (m) => m.FinTreeModule
      ),
  },
  {
    path: 'hr',
    loadChildren: () =>
      import('./features/hr/hr.module').then((m) => m.HrModule),
  },
  {
    path: 'system-settings',
    loadChildren: () =>
      import('./features/system-settings/system-settings.module').then(
        (m) => m.SystemSettingsModule
      ),
  },
  {
    path: 'settings',
    loadChildren: () =>
      import('./features/settings/settings.module').then(
        (m) => m.SettingsModule
      ),
  },
  {
    path: 'task-mangment',
    loadChildren: () =>
      import('./features/task-mangment/task-mangment.module').then(
        (m) => m.TaskMangmentModule
      ),
  },
  {
    path: 'projects',
    loadChildren: () =>
      import('./features/projects/projects-module').then(
        (m) => m.ProjectsModule
      ),
  },
  {
    path: 'crm',
    loadChildren: () =>
      import('./features/crm/crm.module').then((m) => m.CrmModule),
  },
  {
    path: 'reports',
    loadChildren: () =>
      import('./features/reports/reports.module').then((m) => m.ReportsModule),
  },
  { path: '**', redirectTo: '/dashboard' },
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule],
})
export class AppRoutingModule {}
