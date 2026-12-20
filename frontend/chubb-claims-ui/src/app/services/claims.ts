
import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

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
}

@Injectable({
  providedIn: 'root'
})
export class ClaimsService {
  private http = inject(HttpClient);

  private apiUrl = 'http://localhost:5206/api/claims';

  getClaims(): Observable<Claim[]> {
    return this.http.get<Claim[]>(this.apiUrl);
  }
}
