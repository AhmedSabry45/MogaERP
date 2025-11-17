import { Injectable, signal } from '@angular/core';
import { catchError, Observable, of } from 'rxjs';
import { environment } from '../../../env/environment';
import { HttpClient } from '@angular/common/http';
import { PagedResult, project  } from '../models/projects/project';
import { Campaign } from '../models/crm/dm';

@Injectable({
  providedIn: 'root',
})
export class ProjectsService {
  private baseUrl = `${environment.baseUrl}`;
  campaigns = signal<Campaign[]>([]);
  loading = signal<boolean>(false);
  error = signal<string | null>(null);
  constructor(private http: HttpClient) {}

  // get all projects with pagination and search
  getAllProjects(
    pageNumber: number,
    pageSize: number,
    searchTerm: string = '',
    sortDescending: boolean = true
  ): Observable<PagedResult<project>> {
    const url = `${this.baseUrl}Projects?PageNumber=${pageNumber}&PageSize=${pageSize}&SearchTerm=${searchTerm}&SortDescending=${sortDescending}`;
    return this.http.get<PagedResult<project>>(url).pipe(
      catchError((err) => {
        console.error('Error fetching recipt permissions', err);
        return of({ data: [], totalCount: 0 });
      })
    );
  }

  // add project
  addProject(projectData: FormData): Observable<any> {
    const url = `${this.baseUrl}Projects`;
    return this.http.post<any>(url, projectData).pipe(
      catchError((err) => {
        console.error('Error adding project', err);
        return of(null);
      })
    );
  }

  // update project
  editProject(projectId: number, projectData: FormData): Observable<any> {
    const url = `${this.baseUrl}Projects/${projectId}`;
    return this.http.put<any>(url, projectData).pipe(
      catchError((err) => {
        console.error('Error updating project', err);
        return of(null);
      })
    );
  }
  // delete project
  deleteProject(projectId: number): Observable<any> {
    const url = `${this.baseUrl}Projects/${projectId}`;
    return this.http.delete<any>(url).pipe(
      catchError((err) => {
        console.error('Error deleting project', err);
        return of(null);
      })
    );
  }

  // get project by id
  getProjectById(projectId: number): Observable<project | null> {
    const url = `${this.baseUrl}Projects/${projectId}`;
    return this.http.get<project>(url).pipe(
      catchError((err) => {
        console.error('Error fetching project by ID', err);
        return of(null);
      })
    );
  }
  // 
  getCampaignContracts(
    pageNumber: number,
    pageSize: number,
    searchTerm: string = '',
    sortDescending: boolean = true
  ): Observable<PagedResult<Campaign>> {
    this.loading.set(true);
    const url = `${this.baseUrl}Campaigns/contracts?PageNumber=${pageNumber}&PageSize=${pageSize}&SearchTerm=${searchTerm}&SortDescending=${sortDescending}`;
    
    return this.http.get<PagedResult<Campaign>>(url).pipe(
      catchError(err => {
        console.error('Error fetching campaigns', err);
        return of({ data: [], totalCount: 0 });
      })
    );
  }
  getCampaignContractById(id: number) {
    return this.http.get<Campaign>(`${this.baseUrl}Campaigns/contracts/${id}`);
  }
  addCampaignContract(campaign: any) {
    return this.http.post<Campaign>(`${this.baseUrl}Campaigns/contracts`, campaign);
  }
  updateCampaignContract(id: number, campaign: any) {
    return this.http.put<Campaign>(`${this.baseUrl}Campaigns/contracts/${id}`, campaign);
  }
  deleteCampaignContract(id: number) {
    return this.http.delete<Campaign>(`${this.baseUrl}Campaigns/contracts/${id}`);
  }
  getCampaignsByContractId(contractId: number) {
    return this.http.get<any[]>(`${this.baseUrl}Campaigns/contracts/${contractId}/campaigns`);
  }
  addCampaign(campaign: any) {
    return this.http.post<any>(`${this.baseUrl}Campaigns/campaigns`, campaign);
  }
  updateCampaign(id: number, campaign: any) {
    return this.http.put<any>(`${this.baseUrl}Campaigns/campaigns/${id}`, campaign);
  }
  deleteCampaign(id: number) {
    return this.http.delete<any>(`${this.baseUrl}Campaigns/campaigns/${id}`);
  }
  updateSpent(id: number, campaign: any) {
    return this.http.put<any>(`${this.baseUrl}Campaigns/campaigns/${id}/spend`, campaign);
  }
  updateClose(id: number, campaign: any) {
    return this.http.put<any>(`${this.baseUrl}Campaigns/campaigns/${id}/close`, campaign);
  }
}
