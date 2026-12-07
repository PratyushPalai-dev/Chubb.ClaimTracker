import { ClaimStatus } from '../enums/claim-status.enum';

export interface ClaimStatusHistoryResponse {
  id: number;
  fromStatus: ClaimStatus;
  toStatus: ClaimStatus;
  changedBy: string;
  changedAt: string;
  reason: string | null;
}