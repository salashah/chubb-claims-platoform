
import { Routes } from '@angular/router';
import { Dashboard } from './pages/dashboard/dashboard';
import { ClaimsList } from './pages/claims-list/claims-list';
import { SubmitClaim } from './pages/submit-claim/submit-claim';
import { ClaimDetails } from './pages/claim-details/claim-details';

export const routes: Routes = [
  { path: '', component: Dashboard },
  { path: 'claims', component: ClaimsList },
  { path: 'submit', component: SubmitClaim },
  { path: 'claims/:id', component: ClaimDetails },
  { path: '**', redirectTo: '' }
];
