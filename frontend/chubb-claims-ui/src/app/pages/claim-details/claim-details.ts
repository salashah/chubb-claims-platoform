
import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { ClaimsService, Claim } from '../../services/claims';

@Component({
  selector: 'app-claim-details',
  standalone: true,
  imports: [CommonModule, RouterLink, FormsModule],
  templateUrl: './claim-details.html',
  styleUrl: './claim-details.css'
})
export class ClaimDetails implements OnInit {
  private route = inject(ActivatedRoute);
  private claimsService = inject(ClaimsService);

  claim: Claim | null = null;
  loading = true;
  errorMessage = '';
  successMessage = '';

  // Demo officer ID used by the backend
  officerId = '3fa85f64-5717-4562-b3fc-2c963f66afa6';

  approvedAmount: number | null = null;
  approvalNotes = '';
  rejectionReason = '';

  processing = false;

  ngOnInit(): void {
    const claimId = this.route.snapshot.paramMap.get('id');

    if (!claimId) {
      this.errorMessage = 'Claim ID was not provided.';
      this.loading = false;
      return;
    }

    this.loadClaim(claimId);
  }

  loadClaim(id: string): void {
    this.claimsService.getClaimById(id).subscribe({
      next: (data) => {
        this.claim = data;
        this.loading = false;
      },
      error: () => {
        this.errorMessage = 'Unable to load claim details.';
        this.loading = false;
      }
    });
  }

  assignClaim(): void {
    if (!this.claim) return;

    this.processing = true;
    this.errorMessage = '';
    this.successMessage = '';

    this.claimsService.assignClaim(this.claim.id, this.officerId).subscribe({
      next: () => {
        this.successMessage = 'Claim assigned successfully.';
        this.refreshClaim();
      },
      error: (error) => {
        this.errorMessage = error.error?.message || 'Unable to assign claim.';
        this.processing = false;
      }
    });
  }

  approveClaim(): void {
    if (!this.claim || this.approvedAmount === null || this.approvedAmount <= 0) {
      this.errorMessage = 'Please enter a valid approved amount.';
      return;
    }

    this.processing = true;
    this.errorMessage = '';
    this.successMessage = '';

    this.claimsService.approveClaim(
      this.claim.id,
      this.officerId,
      this.approvedAmount,
      this.approvalNotes
    ).subscribe({
      next: () => {
        this.successMessage = 'Claim approved successfully.';
        this.refreshClaim();
      },
      error: (error) => {
        this.errorMessage = error.error?.message || 'Unable to approve claim.';
        this.processing = false;
      }
    });
  }

  rejectClaim(): void {
    if (!this.claim || !this.rejectionReason.trim()) {
      this.errorMessage = 'Please enter a rejection reason.';
      return;
    }

    this.processing = true;
    this.errorMessage = '';
    this.successMessage = '';

    this.claimsService.rejectClaim(
      this.claim.id,
      this.officerId,
      this.rejectionReason
    ).subscribe({
      next: () => {
        this.successMessage = 'Claim rejected successfully.';
        this.refreshClaim();
      },
      error: (error) => {
        this.errorMessage = error.error?.message || 'Unable to reject claim.';
        this.processing = false;
      }
    });
  }

  private refreshClaim(): void {
    if (!this.claim) return;

    this.claimsService.getClaimById(this.claim.id).subscribe({
      next: (data) => {
        this.claim = data;
        this.processing = false;
      },
      error: () => {
        this.processing = false;
      }
    });
  }
}
