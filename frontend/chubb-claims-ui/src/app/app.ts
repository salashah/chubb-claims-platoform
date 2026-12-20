
import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterOutlet } from '@angular/router';
import { ClaimsService, Claim } from './services/claims';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule, RouterOutlet],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App implements OnInit {

  private claimsService = inject(ClaimsService);

  claims: Claim[] = [];
  loading = true;
  errorMessage = '';

  get totalClaims(): number {
    return this.claims.length;
  }

  get underReviewClaims(): number {
    return this.claims.filter(
      claim => claim.status === 'UnderReview' ||
               claim.status === 'Under Review'
    ).length;
  }

  get approvedClaims(): number {
    return this.claims.filter(
      claim => claim.status === 'Approved'
    ).length;
  }

  get rejectedClaims(): number {
    return this.claims.filter(
      claim => claim.status === 'Rejected'
    ).length;
  }

  ngOnInit(): void {
    this.loadClaims();
  }

  loadClaims(): void {
    this.loading = true;
    this.errorMessage = '';

    this.claimsService.getClaims().subscribe({
      next: (data) => {
        this.claims = data;
        this.loading = false;
      },
      error: (error) => {
        console.error('Failed to load claims:', error);
        this.errorMessage = 'Unable to load claims. Please check the API.';
        this.loading = false;
      }
    });
  }
}
