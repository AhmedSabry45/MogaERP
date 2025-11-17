import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../env/environment';
import { signal } from '@angular/core';
import { tap, catchError, of } from 'rxjs';
@Injectable({
  providedIn: 'root'
})
export class TasksService {
  baseUrl = environment.baseUrl
  tasks = signal<any[]>([]);
  loading = signal<boolean>(false);
  error = signal<string | null>(null);
  constructor(private http: HttpClient) { }
  addTask(taskRequest: any): Observable<any> {
    return this.http.post<any>(this.baseUrl + 'TaskManagement', taskRequest);
  }

  // getAllTasks(searchTerm : string , page : number , pageSize : number): Observable<any> {
  //   return this.http.get<any>(this.baseUrl + 'TaskManagement');
  // }

  getAllTasks(searchTerm: string = '', pageNumber: number, pageSize: number, sortDescending: boolean = true) {
    this.loading.set(true);
    return this.http.get<any>(`${this.baseUrl}TaskManagement?SearchTerm=${searchTerm}&pageNumber=${pageNumber}&pageSize=${pageSize}&sortDescending=${sortDescending}`).pipe(
      tap(res => {
        if (res.isSuccess) {
          this.tasks.set(res.result.data);
        } else {
          this.error.set(res.message || 'Error loading tasks');
        }
      }),
      catchError(err => {
        this.error.set('Error loading tasks');
        return of(null);
      }),
      tap(() => this.loading.set(false))
    );
  }

  updateTaskStatus(taskId: number): Observable<any> {
    return this.http.put<any>(
      this.baseUrl + `TaskManagement/UpdateStatus/${taskId}`,
      {},
    );
  }

  deleteOrRestoreTask(id: number): Observable<any> {
    return this.http.delete<any>(`${this.baseUrl}TaskManagement/${id}`);
  }

  getCurrentUserJobLevel(): Observable<any> {
    return this.http.get<any>(this.baseUrl + 'TaskManagement/GetCurrentUserJobLevel');
  }


  addTaskResult(taskId: number, formData: FormData) {
    return this.http.post<any>(
      `${this.baseUrl}TaskManagement/${taskId}/AddResult`,
      formData
    );
  }




}
