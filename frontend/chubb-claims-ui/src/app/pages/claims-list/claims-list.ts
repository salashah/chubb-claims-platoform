
import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ClaimsService, Claim } from '../../services/claims';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-claims-list',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './claims-list.html',
  styleUrl: './claims-list.css'
})
export class ClaimsList implements OnInit {

  private claimsService = inject(ClaimsService);

  claims: Claim[] = [];
  loading = true;
  errorMessage = '';

  searchTerm = '';
  selectedStatus = 'All';
  selectedType = 'All';

  ngOnInit(): void {
    this.loadClaims();
  }

  loadClaims(): void {
    this.claimsService.getClaims().subscribe({
      next: (data) => {
        this.claims = data;
        this.loading = false;
      },
      error: () => {
        this.errorMessage = 'Unable to load claims.';
        this.loading = false;
      }
    });
  }

  get filteredClaims(): Claim[] {
    return this.claims.filter(claim => {

      const search = this.searchTerm.toLowerCase();

      const matchesSearch =
        claim.claimNumber.toLowerCase().includes(search) ||
        claim.policyNumber.toLowerCase().includes(search);

      const matchesStatus =
        this.selectedStatus === 'All' ||
        claim.status === this.selectedStatus;

      const matchesType =
        this.selectedType === 'All' ||
        claim.claimType === this.selectedType;

      return matchesSearch && matchesStatus && matchesType;
    });
  }
}
