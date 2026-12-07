import { ClaimStatus } from '../enums/claim-status.enum';

export interface UpdateClaimStatusRequest {
  newStatus: ClaimStatus;
  reason: string | null;
  rowVersion: string;
}