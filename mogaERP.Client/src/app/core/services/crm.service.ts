import { Injectable, signal } from '@angular/core';
import { environment } from '../../../env/environment';
import { HttpClient } from '@angular/common/http';
import { catchError, Observable, of, tap } from 'rxjs';
import { Lead } from '../models/crm/laed';
import { FollowUp } from '../models/crm/follow-up';
import { Call } from '../models/crm/call';
@Injectable({
  providedIn: 'root'
})

export class CrmService {
  baseUrl = `${environment.baseUrl}`;
  leads = signal<Lead[]>([]);
  followUps = signal<FollowUp[]>([]);
  calls = signal<Call[]>([]);
  loading = signal<boolean>(false);
  error = signal<string | null>(null);
  constructor(private http: HttpClient) { }

  getAllLeads(pageNumber: number, pageSize: number, searchTerm: string = '', sortDescending: boolean = true) {
    this.loading.set(true);
    return this.http.get<any>(`${this.baseUrl}Leads?SearchTerm=${searchTerm}&pageNumber=${pageNumber}&pageSize=${pageSize}&sortDescending=${sortDescending}`).pipe(
      tap(res => {
        if (res.isSuccess) {
          this.leads.set(res.result.data);
        } else {
          this.error.set(res.message || 'Error loading leads');
        }
      }),
      catchError(err => {
        this.error.set('Error loading leads');
        return of(null);
      }),
      tap(() => this.loading.set(false))
    );
  }
  getLeadById(id: number) {
    return this.http.get<any>(`${this.baseUrl}Leads/${id}`);
  }
  addLead(lead: any) {
    return this.http.post<any>(`${this.baseUrl}Leads`, lead);
  }
  updateLead(id: number, status: string) {
    return this.http.put<any>(
      `${this.baseUrl}Leads/${id}/status`,
      JSON.stringify(status),
      {
        headers: { 'Content-Type': 'application/json' }
      }
    );
  }
  deleteLead(id: number) {
    return this.http.delete(`${this.baseUrl}Leads/${id}`);
  }
  importLead(formData: FormData) {
    return this.http.post<any>(`${this.baseUrl}Leads/import`, formData);
  }

  getAllFollowUps(pageNumber: number, pageSize: number, searchTerm: string = '', sortDescending: boolean = true) {
    this.loading.set(true);
    return this.http.get<any>(`${this.baseUrl}Activities/FollowUps?SearchTerm=${searchTerm}&pageNumber=${pageNumber}&pageSize=${pageSize}&sortDescending=${sortDescending}`).pipe(
      tap(res => {
        if (res.isSuccess) {
          this.followUps.set(res.result.data);
        } else {
          this.error.set(res.message || 'Error loading follow-ups');
        }
      }),
      catchError(err => {
        this.error.set('Error loading follow-ups');
        return of(null);
      }),
      tap(() => this.loading.set(false))
    );
  }
  getFollowUpById(id: number) {
    return this.http.get<any>(`${this.baseUrl}Activities/FollowUps/${id}`);
  }
  addFollowUp(followUp: any) {
    return this.http.post<any>(`${this.baseUrl}Activities/FollowUps/Add`, followUp);
  }
  updateFollowUp(id: number, followUp: any) {
    return this.http.put<any>(`${this.baseUrl}Activities/FollowUps/Update/${id}`, followUp);
  }
  deleteFollowUp(id: number) {
    return this.http.delete(`${this.baseUrl}Activities/FollowUps/Delete/${id}`);
  }
  //
  getAllMeetings(pageNumber: number, pageSize: number, searchTerm: string = '', sortDescending: boolean = true) {
    this.loading.set(true);
    return this.http.get<any>(`${this.baseUrl}Activities/Meetings?SearchTerm=${searchTerm}&pageNumber=${pageNumber}&pageSize=${pageSize}&sortDescending=${sortDescending}`).pipe(
      tap(res => {
        if (res.isSuccess) {
          this.followUps.set(res.result.data);
        } else {
          this.error.set(res.message || 'Error loading follow-ups');
        }
      }),
      catchError(err => {
        this.error.set('Error loading follow-ups');
        return of(null);
      }),
      tap(() => this.loading.set(false))
    );
  }
  getMeetingById(id: number) {
    return this.http.get<any>(`${this.baseUrl}Activities/Meetings/${id}`);
  }
  addMeeting(meeting: any) {
    return this.http.post<any>(`${this.baseUrl}Activities/Meetings/Add`, meeting);
  }
  updateMeeting(id: number, meeting: any) {
    return this.http.put<any>(`${this.baseUrl}Activities/Meetings/Update/${id}`, meeting);
  }
  deleteMeeting(id: number) {
    return this.http.delete<any>(`${this.baseUrl}Activities/Meetings/Delete/${id}`);
  }
  //
  getAllCalls(pageNumber: number, pageSize: number, searchTerm: string = '', sortDescending: boolean = true) {
    this.loading.set(true);
    return this.http.get<any>(`${this.baseUrl}Activities/Calls?SearchTerm=${searchTerm}&pageNumber=${pageNumber}&pageSize=${pageSize}&sortDescending=${sortDescending}`).pipe(
      tap(res => {
        if (res.isSuccess) {
          this.calls.set(res.result.data);
        } else {
          this.error.set(res.message || 'Error loading calls');
        }
      }),
      catchError(err => {
        this.error.set('Error loading calls');
        return of(null);
      }),
      tap(() => this.loading.set(false))
    );
  }
  getCallById(id: number) {
    return this.http.get<any>(`${this.baseUrl}Activities/Calls/${id}`);
  }
  addCall(call: any) {
    return this.http.post<any>(`${this.baseUrl}Activities/Calls/Add`, call);
  }
  updateCall(id: number, call: any) {
    return this.http.put<any>(`${this.baseUrl}Activities/Calls/Update/${id}`, call);
  }
  deleteCall(id: number) {
    return this.http.delete(`${this.baseUrl}Activities/Calls/Delete/${id}`);
  }
  getCallTypes(): Observable<any[]> {
    const url = `${this.baseUrl}Activities/GetCallTypes`;
    return this.http.get<any[]>(url).pipe(
      catchError((err) => {
        console.error('Error fetching call types', err);
        return of([]);
      })
    );
  }

  getOutcomes(): Observable<any[]> {
    const url = `${this.baseUrl}Activities/GetOutCome`;
    return this.http.get<any[]>(url).pipe(
      catchError((err) => {
        console.error('Error fetching Outcomes', err);
        return of([]);
      })
    );
  }
}
