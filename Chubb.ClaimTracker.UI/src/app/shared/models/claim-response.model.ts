import { ClaimStatus } from '../enums/claim-status.enum';

export interface ClaimResponse {
  claimId: string;
  customerName: string;
  status: ClaimStatus;
  createdAt: string;
  updatedAt: string;
  rowVersion: string;
  allowedNextStatuses: ClaimStatus[];
}