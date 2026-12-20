
import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { ClaimsService, CreateClaimRequest } from '../../services/claims';

@Component({
  selector: 'app-submit-claim',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './submit-claim.html',
  styleUrl: './submit-claim.css'
})
export class SubmitClaim {

  private claimsService = inject(ClaimsService);
  private router = inject(Router);

  submitting = false;
  successMessage = '';
  errorMessage = '';

  claim: CreateClaimRequest = {
    claimantName: '',
    claimantEmail: '',
    marketCode: 'MY',
    policyNumber: '',
    claimType: 1,
    description: '',
    incidentDate: '',
    estimatedAmount: 0,
    currencyCode: 'MYR'
  };

  submitClaim(): void {
    this.submitting = true;
    this.successMessage = '';
    this.errorMessage = '';

    this.claimsService.createClaim(this.claim).subscribe({
      next: (response) => {
        this.submitting = false;
        this.successMessage = `Claim ${response.claimNumber} submitted successfully!`;

        setTimeout(() => {
          this.router.navigate(['/claims']);
        }, 1500);
      },
      error: (error) => {
        console.error('Claim submission failed:', error);
        this.submitting = false;
        this.errorMessage = 'Unable to submit claim. Please check the information and try again.';
      }
    });
  }
}
