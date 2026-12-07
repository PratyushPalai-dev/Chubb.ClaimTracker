export enum NotificationStatus {
  Pending = 1,
  Sent = 2,
  Failed = 3
}
export const NotificationStatusLabels:
  Record<NotificationStatus, string> = {

  [NotificationStatus.Pending]: 'Pending',
  [NotificationStatus.Sent]: 'Sent',
  [NotificationStatus.Failed]: 'Failed'
};