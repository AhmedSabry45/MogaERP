import { HttpClient } from '@angular/common/http';
import { Injectable, signal } from '@angular/core';
import { catchError, Observable, of } from 'rxjs';
import { environment } from '../../../env/environment';


@Injectable({
  providedIn: 'root',
})
export class DashboardService {
  private baseUrl = `${environment.baseUrl}Dashboard/`;

  loading = signal<boolean>(false);
  error = signal<string | null>(null);

  constructor(private http: HttpClient) { }

  // ===================================================== Total Revenues ===============================================================
  getTotalRevenues(): Observable<any> {
    return this.http.get<any>(`${this.baseUrl}total-revenues`).pipe(
      catchError((err) => {
        console.error('Error fetching total revenues', err);
        this.error.set('فشل في جلب إجمالي الإيرادات');
        return of({ isSuccess: false, message: 'فشل في جلب البيانات', totalRevenues: 0 });
      })
    );
  }

  // ===================================================== Total Expenses ===============================================================
  getTotalExpenses(): Observable<any> {
    return this.http.get<any>(`${this.baseUrl}total-expenses`).pipe(
      catchError((err) => {
        console.error('Error fetching total expenses', err);
        this.error.set('فشل في جلب إجمالي المصروفات');
        return of({ isSuccess: false, message: 'فشل في جلب البيانات', totalExpenses: 0 });
      })
    );
  }

  // نسبة المصروفات إلى الإيرادات
  getExpensesPercentage(): Observable<any> {
    return this.http.get<any>(`${this.baseUrl}expenses-percentage`).pipe(
      catchError((err) => {
        console.error('Error fetching expenses percentage', err);
        this.error.set('فشل في جلب نسبة المصروفات');
        return of({
          isSuccess: false,
          message: 'فشل في جلب البيانات',
          result: 0
        });
      })
    );
  }




  // ===================================================== Net Profit ===============================================================
  getNetProfit(): Observable<any> {
    return this.http.get<any>(`${this.baseUrl}net-profit`).pipe(
      catchError((err) => {
        console.error('Error fetching net profit', err);
        this.error.set('فشل في جلب صافي الأرباح');
        return of({ isSuccess: false, message: 'فشل في جلب البيانات', netProfit: 0 });
      })
    );
  }

  getMonthlyCashFlow() {
    return this.http.get<any>(`${this.baseUrl}monthly-cashflow`).pipe(
      catchError((err) => {
        console.error('Error fetching monthly cash flow', err);
        this.error.set('فشل في جلب بيانات التدفق النقدي');
        return of({
          months: [],
          incomes: [],
          expenses: [],
        });
      })
    );
  }

  getMonthlyProfitGrowth() {
    return this.http.get<any>(`${this.baseUrl}monthly-profit-growth`).pipe(
      catchError((err) => {
        console.error('Error fetching monthly profit growth', err);
        this.error.set('فشل في جلب معدل النمو الشهري للأرباح');
        return of({
          growthRates: [],
        });
      })
    );
  }
  // هامش الربح
  getTotalProfitMargin() {
    return this.http.get<any>(`${this.baseUrl}total-profit-margin`).pipe(
      catchError((err) => {
        console.error('Error fetching total profit margin', err);
        this.error.set('فشل في جلب إجمالي هامش الربح');
        return of({
          isSuccess: false,
          message: 'فشل في جلب البيانات',
          profitMargin: 0,
        });
      })
    );
  }

  // تفاصيل الارباح
  getNetProfitDetails() {
    return this.http.get<any>(`${this.baseUrl}net-profit-details`).pipe(
      catchError((err) => {
        console.error('Error fetching net profit details', err);
        this.error.set('فشل في جلب تفاصيل صافي الربح');
        return of({
          isSuccess: false,
          message: 'فشل في جلب البيانات',
          result: {
            steps: [],
            netProfit: 0
          }
        });
      })
    );
  }


  // تفاصيل المصروفات
  getExpenseBreakdown() {
    return this.http.get<any>(`${this.baseUrl}expense-breakdown`).pipe(
      catchError((err) => {
        console.error('Error fetching expense breakdown', err);
        this.error.set('فشل في جلب تفاصيل المصروفات');
        return of({
          isSuccess: false,
          message: 'فشل في جلب البيانات',
          result: {
            categories: [],
            values: []
          }
        });
      })
    );
  }

  // تفاصيل الإيرادات حسب النوع
  getRevenueDetails() {
    return this.http.get<any>(`${this.baseUrl}revenue-details`).pipe(
      catchError((err) => {
        console.error('Error fetching revenue details', err);
        this.error.set('فشل في جلب تفاصيل الإيرادات');
        return of({
          isSuccess: false,
          message: 'فشل في جلب البيانات',
          result: {
            accounts: [],
            totalRevenue: 0
          }
        });
      })
    );
  }
  // ===================================================== Receivable Payable ===============================================================

  getReceivablePayable() {
    return this.http.get<any>(`${this.baseUrl}receivable-payable`).pipe(
      catchError(err => {
        console.error('Error fetching receivable/payable', err);
        this.error.set('فشل في جلب الذمم المدينة والدائنة');
        return of({
          isSuccess: false,
          message: 'فشل في جلب البيانات',
          result: {
            items: [],
            totalReceivable: 0,
            totalPayable: 0
          }
        });
      })
    );
  }
  // ===================================================== Current Cash Balance ===============================================================
  getCurrentCashBalance(): Observable<any> {
    return this.http.get<any>(`${this.baseUrl}current-cash-balance`).pipe(
      catchError(err => {
        console.error('Error fetching current cash balance', err);
        this.error.set('فشل في جلب الرصيد النقدي');
        return of({ isSuccess: false, message: 'فشل في جلب البيانات', result: 0 });
      })
    );
  }

  // ===================================================== Manufacturing Orders Count ===============================================================
  getManufacturingOrdersCount(): Observable<any> {
    return this.http.get<any>(`${this.baseUrl}manufacturing-orders-count`).pipe(
      catchError((err) => {
        console.error('Error fetching manufacturing orders count', err);
        this.error.set('فشل في جلب عدد أوامر التصنيع');
        return of({ isSuccess: false, message: 'فشل في جلب البيانات', count: 0 });
      })
    );
  }

  // ===================================================== Customers Count ===============================================================
  getCustomersCount(): Observable<any> {
    return this.http.get<any>(`${this.baseUrl}customers-count`).pipe(
      catchError((err) => {
        console.error('Error fetching customers count', err);
        this.error.set('فشل في جلب عدد العملاء');
        return of({ isSuccess: false, message: 'فشل في جلب البيانات', count: 0 });
      })
    );
  }

  getMonthlyCustomersGrowth(): Observable<any> {
    return this.http.get<any>(`${this.baseUrl}customers-growth-monthly`).pipe(
      catchError((err) => {
        console.error('Error fetching customer growth', err);
        this.error.set('فشل في جلب معدل نمو العملاء');
        return of({ isSuccess: false, growth: [] });
      })
    );
  }
  //TopCustomers
  getTopCustomers(): Observable<any> {
    return this.http.get<any>(`${this.baseUrl}top-customers`).pipe(
      catchError(err => {
        console.error('Error fetching top customers', err);
        this.error.set('فشل في جلب أفضل العملاء');
        return of({ isSuccess: false, result: [] });
      })
    );
  }

  getFinancialAlerts(): Observable<any> {
    return this.http.get<any>(`${this.baseUrl}financial-alerts`).pipe(
      catchError(err => {
        console.error('Error fetching financial alerts', err);
        this.error.set('فشل في جلب التنبيهات المالية');
        return of({ isSuccess: false, alerts: [] });
      })
    );
  }

  getNextMonthBalance() {
    return this.http.get<{ balance: number }>(`${this.baseUrl}dashboard/balance/next-month`);
  }







}
