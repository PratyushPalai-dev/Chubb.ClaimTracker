import {
  NotificationStatus
} from '../enums/notification-status.enum';

export interface NotificationResponse {
  id: number;
  claimStatusHistoryId: number | null;
  channel: string | null;
  templateName: string;
  status: NotificationStatus;
  retryCount: number;
  createdAt: string;
  sentAt: string | null;
  nextRetryAt: string | null;
  failureReason: string | null;
}