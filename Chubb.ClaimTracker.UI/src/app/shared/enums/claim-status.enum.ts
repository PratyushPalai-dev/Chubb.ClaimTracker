export enum ClaimStatus {
  Lodged = 1,
  UnderAssessment = 2,
  AwaitingDocuments = 3,
  Approved = 4,
  RepairInProgress = 5,
  Settled = 6,
  Rejected = 7
}
export const ClaimStatusLabels: Record<ClaimStatus, string> = {
  [ClaimStatus.Lodged]: 'Lodged',
  [ClaimStatus.UnderAssessment]: 'Under Assessment',
  [ClaimStatus.AwaitingDocuments]: 'Awaiting Documents',
  [ClaimStatus.Approved]: 'Approved',
  [ClaimStatus.RepairInProgress]: 'Repair In Progress',
  [ClaimStatus.Settled]: 'Settled',
  [ClaimStatus.Rejected]: 'Rejected'
};