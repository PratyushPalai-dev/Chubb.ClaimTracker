\# API Contract — Chubb Claim Tracker



\## 1. Overview



The application exposes RESTful APIs using ASP.NET Core Web API. Swagger/OpenAPI provides interactive API documentation.



\*\*Base URL:\*\* `https://localhost:7142`



\*\*Content Type:\*\* `application/json`



\## 2. API Endpoints



| Method | Endpoint | Description |

|---|---|---|

| GET | /api/claims/{claimId} | Retrieve adjuster claim details |

| PUT | /api/claims/{claimId}/status | Update claim status |

| GET | /api/claims/{claimId}/history | Retrieve claim audit history |

| GET | /api/claims/{claimId}/notifications | Retrieve notification history |

| GET | /api/customer/claims/{claimId} | Retrieve customer-facing claim details |

| POST | /messages | Simulate messaging vendor |



\## 3. Claim Status Enumeration



| Value | Status |

|---|---|

| 1 | Lodged |

| 2 | Under Assessment |

| 3 | Awaiting Documents |

| 4 | Approved |

| 5 | Repair in Progress |

| 6 | Settled |

| 7 | Rejected |



\## 4. Retrieve Claim Details



\*\*GET /api/claims/CLM-1001\*\*



Example response — HTTP 200:



```json

{

&#x20; "claimId": "CLM-1001",

&#x20; "customerName": "Priya N.",

&#x20; "status": 2,

&#x20; "createdAt": "2026-12-01T09:00:00Z",

&#x20; "updatedAt": "2026-12-06T10:00:00Z",

&#x20; "rowVersion": "AAAAAAAAAAE=",

&#x20; "allowedNextStatuses": \[3, 4, 7]

}

```



The backend calculates allowedNextStatuses according to the claim lifecycle rules.



The frontend uses this information to populate the status selection dropdown.



\## 5. Update Claim Status



\*\*PUT /api/claims/CLM-1001/status\*\*



Required headers:



```http

Content-Type: application/json

X-Adjuster-Id: ADJ-001

```



Example request:



```json

{

&#x20; "newStatus": 4,

&#x20; "reason": "Claim assessment completed.",

&#x20; "rowVersion": "AAAAAAAAAAE="

}

```



The rowVersion must be obtained from the latest claim response. The value above is illustrative.



\### Validation Rules



\- Claim must exist.

\- Adjuster identity must be supplied.

\- Requested status must be a valid lifecycle transition.

\- Rejection requires a non-empty reason.

\- Awaiting Documents requires details of the documents needed.

\- RowVersion must match the current database version.

\- Settled and Rejected claims cannot transition to another status.



\### Response



HTTP 200 returns the updated ClaimResponse, including the new RowVersion and allowed next statuses.



HTTP 409 indicates a concurrency conflict.



The frontend must refresh the claim and allow the adjuster to review the latest status before attempting another update.



\## 6. Allowed Status Transitions



| Current Status | Allowed Next Statuses |

|---|---|

| Lodged | Under Assessment, Rejected |

| Under Assessment | Awaiting Documents, Approved, Rejected |

| Awaiting Documents | Under Assessment |

| Approved | Repair in Progress, Settled |

| Repair in Progress | Settled |

| Settled | None |

| Rejected | None |



Business rules are enforced by the backend regardless of frontend validation.



\## 7. Claim Audit History



\*\*GET /api/claims/CLM-1001/history\*\*



Example response:



```json

\[

&#x20; {

&#x20;   "id": 1,

&#x20;   "fromStatus": 2,

&#x20;   "toStatus": 4,

&#x20;   "changedBy": "ADJ-001",

&#x20;   "changedAt": "2026-12-06T10:00:00Z",

&#x20;   "reason": "Claim assessment completed."

&#x20; }

]

```



Audit records capture who changed the claim, when it changed, the previous status, the new status and the associated reason.



\## 8. Notification History



\*\*GET /api/claims/CLM-1001/notifications\*\*



Example response:



```json

\[

&#x20; {

&#x20;   "id": 1,

&#x20;   "claimStatusHistoryId": 1,

&#x20;   "channel": "Email",

&#x20;   "templateName": "claim\_approved",

&#x20;   "status": 2,

&#x20;   "retryCount": 0,

&#x20;   "createdAt": "2026-12-06T10:00:00Z",

&#x20;   "sentAt": "2026-12-06T10:00:05Z",

&#x20;   "nextRetryAt": null,

&#x20;   "failureReason": null

&#x20; }

]

```



\### Notification Status Enumeration



| Value | Status |

|---|---|

| 1 | Pending |

| 2 | Sent |

| 3 | Failed |



Sent represents acceptance by the messaging vendor rather than confirmed customer delivery.



\## 9. Customer Claim Tracking



\*\*GET /api/customer/claims/CLM-1001\*\*



Example response:



```json

{

&#x20; "claimId": "CLM-1001",

&#x20; "status": 4,

&#x20; "statusTitle": "Claim Approved",

&#x20; "statusDescription": "Your claim has been approved.",

&#x20; "nextAction": "Please wait for settlement or repair arrangements.",

&#x20; "createdAt": "2026-12-01T09:00:00Z",

&#x20; "updatedAt": "2026-12-06T10:00:00Z"

}

```



The customer-facing API exposes only the information necessary for claim tracking.



Internal audit records, adjuster identity, customer contact details, notification processing information and concurrency tokens are excluded.



Cache-control headers prevent reuse of stale cached responses.



\## 10. Messaging Vendor Contract



\*\*POST /messages\*\*



Required headers:



```http

Content-Type: application/json

Idempotency-Key: unique-notification-key

```



Example request:



```json

{

&#x20; "recipient": "priya@example.com",

&#x20; "template": "claim\_approved",

&#x20; "payload": {

&#x20;   "claimId": "CLM-1001"

&#x20; }

}

```



Example HTTP 202 response:



```json

{

&#x20; "messageId": "example-message-id"

}

```



\### Vendor Behavior



\- HTTP 202: Message accepted.

\- HTTP 503: Temporary vendor failure.

\- HTTP 429: Rate limit exceeded, with Retry-After.

\- Simulated response latency between 200 milliseconds and 3 seconds.

\- Repeated idempotency keys within 24 hours return the original accepted message identifier.



The notification processor reuses the same idempotency key across retries.



\## 11. Error Handling



| HTTP Status | Meaning |

|---|---|

| 200 | Successful claim operation |

| 202 | Vendor accepted notification |

| 400 | Invalid request or lifecycle transition |

| 404 | Claim not found |

| 409 | Optimistic concurrency conflict |

| 429 | Vendor rate limit exceeded |

| 500 | Unexpected server error |

| 503 | Temporary vendor unavailability |



Application exceptions are handled centrally using ASP.NET Core exception handling and ProblemDetails responses.



\## 12. API Contract Ownership



The backend team owns the API contract, business rules and DTO definitions.



Frontend and backend developers collaborate on contract changes before implementation.



Swagger/OpenAPI acts as the executable API reference.



Database entities are not exposed directly through the API. DTOs separate persistence concerns from external contracts.



\## 13. Contract Evolution Strategy



To maintain backward compatibility:



\- Prefer additive changes, such as introducing optional response properties.

\- Avoid removing or renaming existing properties.

\- Preserve existing enum numeric values.

\- Coordinate new lifecycle statuses with frontend consumers.

\- Maintain consistent HTTP status codes and error response structures.

\- Introduce a new API version for breaking changes.

\- Add automated contract and integration tests.



Explicit API versioning is a future improvement and is not implemented in the current assessment.



\## 14. Security Considerations



Authentication is outside the assessment scope.



The X-Adjuster-Id header represents the assumed adjuster identity and is not an authentication mechanism.



Production implementation must introduce authenticated identities, authorization policies, customer ownership validation and appropriate protection of personal information.



All request and response examples in this document are illustrative. Swagger reflects the implemented API contract.

