import { ClaimStatus } from '../enums/claim-status.enum';

export interface CustomerClaimResponse {
  claimId: string;
  status: ClaimStatus;
  statusTitle: string;
  statusDescription: string;
  nextAction: string;
  createdAt: string;
  updatedAt: string;
}