\# Data Model — Chubb Claim Tracker



\## 1. Overview



The application uses Microsoft SQL Server with Entity Framework Core 8 and a Code First approach.



The data model supports claim lifecycle management, audit history, optimistic concurrency, reliable notification processing and vendor idempotency.



\## 2. Entity Relationships



```text

Claims

&#x20; |

&#x20; | 1-to-Many

&#x20; |

&#x20; +---- ClaimStatusHistory

&#x20; |          |

&#x20; |          | 1-to-Many

&#x20; |          |

&#x20; +---- Notifications



VendorMessageReceipts

&#x20; (Independent vendor-side idempotency records)

```



\## 3. Claims



Stores the current state of an insurance claim and customer notification preferences.



| Column | Data Type | Description |

|---|---|---|

| ClaimId | varchar(20) | Primary key |

| CustomerName | nvarchar(100) | Customer name |

| Email | nvarchar(254), nullable | Customer email address |

| PhoneNumber | varchar(20), nullable | Customer mobile number |

| IsEmailOptedIn | bit | Email notification preference |

| IsSmsOptedIn | bit | SMS notification preference |

| Status | int | Current claim status |

| CreatedAt | datetime2 | Claim creation timestamp |

| UpdatedAt | datetime2 | Last modification timestamp |

| RowVersion | rowversion | Optimistic concurrency token |



\### Design Considerations



\- ClaimId uniquely identifies a claim.

\- Status represents the current lifecycle state.

\- Contact preferences determine eligible notification channels.

\- RowVersion prevents silent overwrites during concurrent updates.

\- Timestamps are maintained in UTC.



\## 4. ClaimStatusHistory



Stores the audit trail for successful claim status transitions.



| Column | Data Type | Description |

|---|---|---|

| Id | bigint | Primary key, identity |

| ClaimId | varchar(20) | Foreign key referencing Claims |

| FromStatus | int | Previous claim status |

| ToStatus | int | New claim status |

| ChangedBy | nvarchar(100) | Adjuster identity |

| ChangedAt | datetime2 | Transition timestamp |

| Reason | nvarchar(1000), nullable | Reason or remarks |



\### Design Considerations



\- A claim can have multiple status history records.

\- Each successful status transition creates an audit record.

\- History records are treated as append-only by the application.

\- The ClaimId and ChangedAt composite index supports efficient history retrieval.

\- Restrictive foreign key deletion behavior protects related history records.



\## 5. Notifications



Stores durable notification intents and their processing lifecycle.



This table also acts as the transactional outbox.



| Column | Data Type | Description |

|---|---|---|

| Id | bigint | Primary key, identity |

| ClaimId | varchar(20) | Foreign key referencing Claims |

| ClaimStatusHistoryId | bigint, nullable | Related audit record |

| Recipient | nvarchar(254), nullable | Notification destination |

| Channel | varchar(20), nullable | Email or SMS |

| TemplateName | nvarchar(100) | Notification template |

| Payload | nvarchar(max) | Serialized notification data |

| Status | int | Processing status |

| IdempotencyKey | varchar(100) | Unique notification identifier |

| RetryCount | int | Retry counter |

| CreatedAt | datetime2 | Notification creation timestamp |

| FirstAttemptAt | datetime2, nullable | First processing attempt |

| LastAttemptAt | datetime2, nullable | Latest processing attempt |

| NextRetryAt | datetime2, nullable | Next eligible processing time |

| SentAt | datetime2, nullable | Vendor acceptance timestamp |

| VendorMessageId | nvarchar(100), nullable | Vendor message identifier |

| FailureReason | nvarchar(1000), nullable | Failure details |



\### Notification Status



| Value | Status | Description |

|---|---|---|

| 1 | Pending | Awaiting processing or retry |

| 2 | Sent | Accepted by the messaging vendor |

| 3 | Failed | Permanent failure or retry deadline exceeded |



\### Design Considerations



\- Notification records are persisted before asynchronous delivery.

\- Email and SMS notifications have separate records and idempotency keys.

\- A unique index on IdempotencyKey prevents duplicate keys in the outbox.

\- Status and NextRetryAt support efficient retrieval of eligible notifications.

\- ClaimId and CreatedAt support notification history queries.

\- Failed records remain visible to adjusters.

\- Missing valid contact details result in a failed notification record without preventing the claim status update.



\## 6. VendorMessageReceipts



Stores accepted message identifiers for the local messaging vendor simulation.



| Column | Data Type | Description |

|---|---|---|

| Id | bigint | Primary key, identity |

| IdempotencyKey | varchar(100) | Unique request identifier |

| MessageId | nvarchar(100) | Vendor-generated message identifier |

| CreatedAt | datetime2 | Message acceptance timestamp |

| ExpiresAt | datetime2 | Idempotency expiration timestamp |



\### Design Considerations



\- IdempotencyKey has a unique index.

\- ExpiresAt supports expiration-related queries.

\- Repeated requests using the same valid idempotency key return the original message identifier.

\- The vendor idempotency window is 24 hours.

\- Persistent receipts allow the simulated vendor to retain accepted message information across application restarts.

\- This table represents vendor-side behavior for local development. A real vendor would maintain its own idempotency records.



\## 7. Claim Lifecycle



| Value | Status |

|---|---|

| 1 | Lodged |

| 2 | Under Assessment |

| 3 | Awaiting Documents |

| 4 | Approved |

| 5 | Repair in Progress |

| 6 | Settled |

| 7 | Rejected |



Lifecycle rules are enforced in the business layer.



Settled and Rejected are terminal states.



\## 8. Transaction Management



A successful claim status update involves:



1\. Retrieving the claim and its current RowVersion.

2\. Validating the requested transition.

3\. Updating the claim status.

4\. Creating a claim status history record.

5\. Creating notification outbox records when required.

6\. Persisting all changes through a single Unit of Work SaveChangesAsync operation.



EF Core and SQL Server provide transactional consistency for this operation.



If the update fails because of a concurrency conflict, the operation is rejected and HTTP 409 is returned.



The messaging vendor is not called inside the claim update transaction.



\## 9. Optimistic Concurrency



SQL Server automatically updates RowVersion whenever a claim record is modified.



The frontend receives the current RowVersion through the claim API and sends it back when requesting a status update.



EF Core uses the original concurrency token to detect conflicting updates.



This avoids holding database locks while an adjuster reviews a claim.



\## 10. Notification Processing



The background worker retrieves pending notifications that are eligible for processing.



For each notification:



\- The existing idempotency key is reused.

\- Attempt timestamps are recorded.

\- Successful vendor acceptance updates the status to Sent.

\- Transient failures schedule another retry.

\- Permanent failures update the status to Failed.

\- Retry attempts are limited to a 23-hour window.



The retry window is shorter than the vendor's 24-hour idempotency window.



\## 11. Seed Data



| Claim ID | Customer | Initial Status | Contact Preference |

|---|---|---|---|

| CLM-1001 | Priya N. | Lodged | Email and SMS |

| CLM-1002 | Marcus T. | Under Assessment | Email only |

| CLM-1003 | Elena R. | Awaiting Documents | No valid contact details |



Seed data is configured through Entity Framework Core and applied through database migrations.



\## 12. Data Ownership and Security



\- Claims owns the current claim state.

\- ClaimStatusHistory owns the historical transition records.

\- Notifications owns notification processing state.

\- VendorMessageReceipts owns simulated vendor acceptance records.

\- Database entities remain internal to the persistence layer.

\- API consumers receive dedicated DTOs.

\- Customer-facing responses exclude internal processing information and concurrency tokens.



Production implementation should introduce access controls, encryption policies, data retention policies and protection of personally identifiable information.



\## 13. Known Limitations and Future Improvements



\- Distributed notification worker coordination is not implemented.

\- Database-level integration testing for transaction rollback and simultaneous updates should be expanded.

\- Vendor receipt retention and cleanup policies should be formalized.

\- Notification delivery webhook events are not currently persisted.

\- Database-level audit immutability and production retention policies should be introduced.

\- Index performance should be evaluated against production-scale workloads.



The current data model is designed for a locally executable assessment and provides a foundation for future production enhancements.

