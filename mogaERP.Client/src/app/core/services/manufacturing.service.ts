import { Injectable, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../env/environment';
import { Observable, of } from 'rxjs';
import { catchError } from 'rxjs/operators';
@Injectable({
  providedIn: 'root',
})
export class ManufacturingService {
  private baseUrl = `${environment.baseUrl}`;
  products = signal<any[]>([]);
  productOrders = signal<any[]>([]);
  constructor(private http: HttpClient) {}

  getAllProducts(
    pageNumber: number,
    pageSize: number,
    searchTerm: string = '',
    sortDescending: boolean = true
  ): Observable<any> {
    const url = `${this.baseUrl}Products?PageNumber=${pageNumber}&PageSize=${pageSize}&SearchTerm=${searchTerm}&SortDescending=${sortDescending}`;
    return this.http.get<any>(url).pipe(
      catchError((err) => {
        console.error('Error fetching products', err);
        return of({ data: [], totalCount: 0 });
      })
    );
  }
  getProductById(id: number) {
    return this.http.get<any>(`${this.baseUrl}Products/${id}`);
  }

  addProduct(request: Partial<any>) {
    return this.http.post<any>(`${this.baseUrl}Products`, request);
  }

  updateProduct(id: number, request: Partial<any>) {
    return this.http.put<any>(`${this.baseUrl}Products/${id}`, request);
  }

  deleteProduct(id: number) {
    return this.http.delete(`${this.baseUrl}Products/${id}`);
  }

  getBOMByProductId(id: number) {
    return this.http.get<any>(`${this.baseUrl}Products/${id}/BOM`);
  }

  updateBOMByProductId(id: number, request: Partial<any>) {
    return this.http.put<any>(`${this.baseUrl}Products/${id}/BOM`, request);
  }
  //
  getItemStoreBalance(itemId: number, storeId: number) {
    const url = `${this.baseUrl}Manufacturing/GetItemStoreBalance?itemId=${itemId}&storeId=${storeId}`;
    return this.http.get<any>(url).pipe(
      catchError((err) => {
        console.error('Error fetching product orders', err);
        return of({ data: [], totalCount: 0 });
      })
    );
  }
  getAllProductOrders(
    pageNumber: number,
    pageSize: number,
    searchTerm: string = '',
    sortDescending: boolean = true
  ): Observable<any> {
    const url = `${this.baseUrl}Manufacturing?PageNumber=${pageNumber}&PageSize=${pageSize}&SearchTerm=${searchTerm}&SortDescending=${sortDescending}`;
    return this.http.get<any>(url).pipe(
      catchError((err) => {
        console.error('Error fetching product orders', err);
        return of({ data: [], totalCount: 0 });
      })
    );
  }
  getProductOrderById(id: number) {
    return this.http.get<any>(`${this.baseUrl}Manufacturing/${id}`);
  }
  addProductOrder(request: Partial<any>) {
    return this.http.post<any>(`${this.baseUrl}Manufacturing`, request);
  }
  updateProductOrder(id: number, request: Partial<any>) {
    return this.http.put<any>(`${this.baseUrl}Manufacturing/${id}`, request);
  }
  deleteProductOrder(id: number) {
    return this.http.delete(`${this.baseUrl}Manufacturing/${id}`);
  }
  updateStatus(id: number, status: string) {
    return this.http.put(`${this.baseUrl}Manufacturing/UpdateStatus/${id}`, {
      status: status,
    });
  }
  getAllOperations(
    pageNumber: number,
    pageSize: number,
    searchTerm: string = '',
    sortDescending: boolean = true
  ) {
    const url = `${this.baseUrl}Manufacturing/All-Operations?PageNumber=${pageNumber}&PageSize=${pageSize}&SearchTerm=${searchTerm}&SortDescending=${sortDescending}`;
    return this.http.get<any>(url).pipe(
      catchError((err) => {
        console.error('Error fetching operations', err);
        return of({ data: [], totalCount: 0 });
      })
    );
  }
  completeOperation(orderId: number, operationId: number, request: any) {
    return this.http.post<any>(
      `${this.baseUrl}Manufacturing/${orderId}/CompleteOperation/${operationId}`,
      request
    );
  }
}
