
import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface ClaimStatusHistory {
  id: string;
  previousStatus: string | null;
  newStatus: string;
  changedByUserId: string;
  notes: string;
  changedAtUtc: string;
}

export interface Claim {
  id: string;
  claimNumber: string;
  claimantId: string;
  policyNumber: string;
  claimType: string;
  description: string;
  incidentDate: string;
  estimatedAmount: number;
  currencyCode: string;
  approvedAmount: number | null;
  status: string;
  assignedOfficerId: string | null;
  createdAtUtc: string;
  statusHistory?: ClaimStatusHistory[];
}

export interface CreateClaimRequest {
  claimantName: string;
  claimantEmail: string;
  marketCode: string;
  policyNumber: string;
  claimType: number;
  description: string;
  incidentDate: string;
  estimatedAmount: number;
  currencyCode: string;
}

@Injectable({
  providedIn: 'root'
})
export class ClaimsService {

  private http = inject(HttpClient);

  private apiUrl = 'http://localhost:5206/api/claims';

  // Retrieve all claims
  getClaims(): Observable<Claim[]> {
    return this.http.get<Claim[]>(this.apiUrl);
  }

  // Retrieve one claim by ID
  getClaimById(id: string): Observable<Claim> {
    return this.http.get<Claim>(`${this.apiUrl}/${id}`);
  }

  // Submit a new claim
  createClaim(request: CreateClaimRequest): Observable<Claim> {
    return this.http.post<Claim>(this.apiUrl, request);
  }

  assignClaim(id: string, officerId: string): Observable<any> {
  return this.http.post(`${this.apiUrl}/${id}/assign`, {
    officerId
  });
}

approveClaim(
  id: string,
  officerId: string,
  approvedAmount: number,
  notes: string
): Observable<any> {
  return this.http.post(`${this.apiUrl}/${id}/approve`, {
    officerId,
    approvedAmount,
    notes
  });
}

rejectClaim(
  id: string,
  officerId: string,
  reason: string
): Observable<any> {
  return this.http.post(`${this.apiUrl}/${id}/reject`, {
    officerId,
    reason
  });
}
}
