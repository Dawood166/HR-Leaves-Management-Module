import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { Employee, LeaveBalance, LeaveRequest, LeaveStatus, LeaveType, Settlement } from './models';

const API_BASE = 'http://localhost:5156/api';

@Injectable({ providedIn: 'root' })
export class ApiService {
  private readonly http = inject(HttpClient);

  employees(): Observable<Employee[]> {
    return this.http.get<Employee[]>(`${API_BASE}/employees`);
  }

  leaveTypes(): Observable<LeaveType[]> {
    return this.http.get<LeaveType[]>(`${API_BASE}/leave-types`);
  }

  saveLeaveType(payload: Omit<LeaveType, 'id'>, id?: number): Observable<LeaveType> {
    return id
      ? this.http.put<LeaveType>(`${API_BASE}/leave-types/${id}`, payload)
      : this.http.post<LeaveType>(`${API_BASE}/leave-types`, payload);
  }

  balances(employeeId?: number): Observable<LeaveBalance[]> {
    let params = new HttpParams();
    if (employeeId) params = params.set('employeeId', employeeId);
    return this.http.get<LeaveBalance[]>(`${API_BASE}/leave-balances`, { params });
  }

  requests(filters: Record<string, string | number | null | undefined>): Observable<LeaveRequest[]> {
    let params = new HttpParams();
    for (const [key, value] of Object.entries(filters)) {
      if (value !== null && value !== undefined && value !== '') params = params.set(key, value);
    }
    return this.http.get<LeaveRequest[]>(`${API_BASE}/leave-requests`, { params });
  }

  createRequest(payload: { employeeId: number; leaveTypeId: number; startDate: string; endDate: string; reason: string }): Observable<LeaveRequest> {
    return this.http.post<LeaveRequest>(`${API_BASE}/leave-requests`, payload);
  }

  approve(id: number): Observable<LeaveRequest> {
    return this.http.post<LeaveRequest>(`${API_BASE}/leave-requests/${id}/approve`, {});
  }

  reject(id: number, comment: string): Observable<LeaveRequest> {
    return this.http.post<LeaveRequest>(`${API_BASE}/leave-requests/${id}/reject`, { comment });
  }

  cancel(id: number): Observable<LeaveRequest> {
    return this.http.post<LeaveRequest>(`${API_BASE}/leave-requests/${id}/cancel`, {});
  }

  bulkDecision(requestIds: number[], decision: LeaveStatus, comment?: string): Observable<LeaveRequest[]> {
    return this.http.post<LeaveRequest[]>(`${API_BASE}/leave-requests/bulk-decision`, { requestIds, decision, comment });
  }

  settlements(employeeId?: number): Observable<Settlement[]> {
    let params = new HttpParams();
    if (employeeId) params = params.set('employeeId', employeeId);
    return this.http.get<Settlement[]>(`${API_BASE}/settlements`, { params });
  }

  createSettlement(payload: { employeeId: number; leaveTypeId: number; adjustmentDays: number; reason: string }): Observable<Settlement> {
    return this.http.post<Settlement>(`${API_BASE}/settlements`, payload);
  }

  exportUrl(): string {
    return `${API_BASE}/leave-requests/export`;
  }
}
