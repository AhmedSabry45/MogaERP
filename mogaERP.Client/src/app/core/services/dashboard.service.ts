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





}
