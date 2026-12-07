&#x20;Chubb Claim Tracker



1\. Project Overview



A full-stack Claim Status Tracking application developed for the Chubb Engineering Center of Innovation (CECI) technical assessment.



The application enables insurance adjusters to manage claim lifecycle transitions, maintain an audit trail, trigger reliable customer notifications and provide customers with visibility into their claim progress.



2\. Technology Stack



| Layer | Technology |

|---|---|

| Backend | ASP.NET Core Web API (.NET 8) |

| Frontend | Angular 17 |

| UI | Angular Material, CSS |

| ORM | Entity Framework Core 8 |

| Database | Microsoft SQL Server |

| Background Processing | .NET BackgroundService |

| API Documentation | Swagger / OpenAPI |

| Backend Testing | xUnit, Moq |

| Frontend Testing | Jasmine, Karma |

| Version Control | Git |



3\. Architecture



The application follows a layered monolithic architecture with separation of responsibilities.



\- \*\*API:\*\* Controllers, HTTP request handling, exception handling and background worker hosting.

\- \*\*Business:\*\* Business rules, claim lifecycle validation, notification processing, DTOs and service interfaces.

\- \*\*DataAccess:\*\* EF Core, database entities, repositories, Unit of Work, migrations and seed data.

\- \*\*UI:\*\* Angular adjuster dashboard and customer claim tracking portal.

\- \*\*Tests:\*\* Automated tests covering core business rules and failure scenarios.



4\. Implemented Features



&#x20;Adjuster Dashboard



\- Search claims by claim reference number.

\- View current claim status.

\- Display only valid next statuses.

\- Update claim status with adjuster identity and remarks.

\- Detect concurrent updates using optimistic concurrency.

\- Handle HTTP 409 conflicts and allow claim refresh.

\- View claim status audit history.

\- Monitor pending, sent and failed notifications.



Customer Claim Tracker



\- Search claims by reference number.

\- Display customer-friendly claim status and next actions.

\- Visualize claim lifecycle progress.

\- Automatically refresh active claims every 30 seconds.

\- Support manual refresh.

\- Preserve last known information during background refresh failures.

\- Display data freshness information.

\- Stop automatic polling for settled and rejected claims.



Reliable Notifications



\- Database-backed transactional outbox.

\- Asynchronous notification processing.

\- Email and SMS notification intents based on customer preferences.

\- Persistent idempotency keys.

\- Exponential retry backoff.

\- Support for HTTP 429 Retry-After.

\- Retry deadline aligned with the vendor's idempotency window.

\- Visible notification failure when valid customer contact details are unavailable.

\- Local messaging vendor simulation.



The Sent status represents vendor acceptance, not confirmed delivery to the customer.



5\. Prerequisites



\- .NET 8 SDK or compatible SDK with .NET 8 runtime.

\- SQL Server or SQL Server Express.

\- Node.js compatible with Angular 17.

\- npm.

\- Git.

\- Chrome for frontend automated testing.

\- Entity Framework Core CLI tools.



Visual Studio, Visual Studio Code and SQL Server Management Studio are recommended for local development.



6\. Running the Backend



Execute the following commands from the repository root.



```bash

dotnet restore

```



Database Configuration



Open:



```text

Chubb.ClaimTracker.API/appsettings.Development.json

```



Update the existing database connection string according to your local SQL Server instance.



Example connection string:



```text

Server=localhost;Database=ChubbClaimTrackerDB;Trusted\_Connection=True;Encrypt=True;TrustServerCertificate=True;

```



TrustServerCertificate is intended for local development only.



Apply Database Migrations



Install the EF Core CLI tool if it is not already available.



```bash

dotnet tool install --global dotnet-ef --version 8.0.0

```



Apply the migrations:



```bash

dotnet ef database update --project Chubb.ClaimTracker.DataAccess --startup-project Chubb.ClaimTracker.API

```



Start the API



Trust the local development HTTPS certificate if required.



```bash

dotnet dev-certs https --trust

```



Run the API:



```bash

dotnet run --project Chubb.ClaimTracker.API --launch-profile https

```



Swagger:



```text

https://localhost:7142/swagger

```



Ensure the API launch profile, frontend API base URL and messaging vendor base URL use the same configured HTTPS port.



The notification background worker starts with the API.



7\. Running the Frontend



Open a separate terminal.



```bash

cd Chubb.ClaimTracker.UI

npm ci

npm start

```



Application URL:



```text

http://localhost:4200

```



Adjuster Dashboard:



```text

http://localhost:4200/adjuster

```



Customer Claim Tracker:



```text

http://localhost:4200/customer

```



\## 8. Seed Data



A newly initialized database contains the following claims:



| Claim ID | Customer | Initial Status | Scenario |

|---|---|---|---|

| CLM-1001 | Priya N. | Lodged | Happy path, email and SMS |

| CLM-1002 | Marcus T. | Under Assessment | Concurrent updates, email only |

| CLM-1003 | Elena R. | Awaiting Documents | No valid customer contact details |



Existing local database records may have different statuses following manual testing.



9\. API Endpoints



| Method | Endpoint | Purpose |

|---|---|---|

| GET | /api/claims/{claimId} | Retrieve claim details |

| PUT | /api/claims/{claimId}/status | Update claim status |

| GET | /api/claims/{claimId}/history | Retrieve audit history |

| GET | /api/claims/{claimId}/notifications | Retrieve notification records |

| GET | /api/customer/claims/{claimId} | Retrieve customer-facing claim details |

| POST | /messages | Local messaging vendor stub |



The adjuster status update endpoint requires the X-Adjuster-Id request header.



The RowVersion returned by the claim API must be supplied when updating a claim.



10\. Key Design Decisions



\### Layered Architecture



A layered monolith was selected instead of microservices to reduce deployment and operational complexity while maintaining separation of responsibilities.



\### Optimistic Concurrency



SQL Server RowVersion is used to prevent silent overwrites when multiple adjusters update the same claim.



Conflicting updates return HTTP 409, allowing the adjuster to refresh and review the latest information.



\### Transactional Outbox



The claim update, audit history and notification intent are persisted through a single EF Core SaveChanges operation.



Notification delivery is handled asynchronously, preventing vendor failures from blocking claim status updates.



\### Notification Retry and Idempotency



Transient vendor failures are retried using exponential backoff. HTTP 429 responses can provide a Retry-After value.



A persistent idempotency key is reused across retry attempts.



The retry window is limited to 23 hours to remain within the vendor's 24-hour idempotency window.



\### Customer Data Freshness



Polling every 30 seconds was selected instead of WebSockets or SignalR because claim status changes are relatively infrequent and polling reduces implementation complexity.



The application preserves previously retrieved claim information during background refresh failures.



\### Technology Selection



Angular was selected for its component-based architecture, reactive forms, RxJS and Angular Material integration.



SQL Server was selected for transactional consistency, relational integrity and native RowVersion support.



\## 11. Automated Testing



\### Backend Tests



From the repository root:



```bash

dotnet test Chubb.ClaimTracker.Tests

```



Backend coverage includes:



\- Claim lifecycle transition rules.

\- Invalid transition validation.

\- Optimistic concurrency handling.

\- Audit history creation.

\- Notification outbox creation.

\- Missing customer contact details.

\- Transient and permanent vendor failures.

\- Retry backoff and retry deadlines.

\- Idempotency key reuse.



\### Frontend Tests



Navigate to the Angular project:



```bash

cd Chubb.ClaimTracker.UI

```



Run the implemented claim service tests:



```bash

npx ng test --watch=false --browsers=ChromeHeadless --include="src/app/core/services/claim.service.spec.ts"

```



Run adjuster component tests:



```bash

npx ng test --watch=false --browsers=ChromeHeadless --include="src/app/features/adjuster/claim-management/claim-management.component.spec.ts"

```



Run customer component tests:



```bash

npx ng test --watch=false --browsers=ChromeHeadless --include="src/app/features/customer/claim-tracking/claim-tracking.component.spec.ts"

```



\### Test Results



| Test Suite | Passed Tests |

|---|---:|

| Backend xUnit | 67 |

| Angular ClaimService | 8 |

| Angular ClaimManagementComponent | 6 |

| Angular ClaimTrackingComponent | 8 |

| Total | 89 |



These results cover the targeted test suites. The complete Angular test suite has not been independently verified.



\### Production Build



```bash

npx ng build --configuration production

```



Component stylesheet budgets were adjusted to accommodate the custom dashboard and responsive layouts.



&#x20;12. Manual Demonstration Scenarios



\### Happy Path



Search for CLM-1001 and perform valid lifecycle transitions. Review the audit history and notification records.



\### Concurrent Updates



Open CLM-1002 in two browser tabs. Update the claim from the first tab and attempt another update using the stale version in the second tab.



The second update should display a concurrency conflict and require a refresh.



&#x20;Missing Customer Contact Details



Move CLM-1003 through valid transitions to a notification-triggering status.



The claim update should succeed while the notification failure remains visible to the adjuster.



Vendor Failure and Recovery



During a simulated vendor outage, notification records remain pending and retry attempts are scheduled. Once the vendor recovers, eligible notifications can be accepted without another claim status update.



Customer Tracking



Open the same claim in the customer portal. Observe the current status, progress tracker, next action and automatic refresh behavior.



13\. Assumptions and Scope



\- Authentication and authorization are outside the assessment scope.

\- Adjuster identity is supplied through a request header.

\- Seed claims represent existing lifecycle snapshots.

\- Reopening rejected or settled claims is outside scope.

\- Messaging is simulated using a local vendor stub.

\- The background notification worker is intended for single-instance execution.

\- All seed customer information is demonstration data.



14\. Known Gaps



\- Real messaging vendor integration is not implemented.

\- Delivered and bounced webhook processing is not implemented.

\- Distributed notification worker coordination is not implemented.

\- Database transaction rollback and simultaneous database update scenarios require additional integration tests.

\- End-to-end vendor duplicate prevention and rate limiting require further verification.

\- Full Angular test-suite execution remains to be verified.

\- Accessibility features are included, but formal screen-reader and contrast testing remains outstanding.

\- Customer polling continues after an initial HTTP 404 and should be stopped.

\- Frontend validation for Awaiting Documents should be aligned with backend validation.

\- Customer progress is inferred from lifecycle status rather than complete historical events.

\- Customer-specific document instructions and rejection details could be improved.

\- Component CSS can be optimized further.

\- Framework versions and dependencies should be reviewed before production deployment.

\- The assessment's referenced Appendix C design proposal was not included in the supplied brief, preventing a source-specific peer review.



15\. Future Improvements



1\. Add SQL Server integration tests for transaction atomicity and concurrency.

2\. Add end-to-end vendor idempotency and rate-limit tests.

3\. Introduce distributed worker coordination and dead-letter handling.

4\. Integrate a production messaging provider.

5\. Implement delivery webhooks with duplicate and out-of-order event handling.

6\. Introduce authentication and authorization before production exposure.

7\. Add structured logging, correlation IDs, monitoring and alerting.

8\. Improve accessibility and expand automated frontend testing.

9\. Optimize customer polling and frontend performance.



For production-scale messaging, Azure Service Bus could be introduced alongside the transactional outbox to support durable messaging, independent consumers and dead-letter queues.



&#x20;16. Supporting Documentation



\- Scoping and assumptions note.

\- API contract.

\- Data model.

\- Architecture Decision Record.

\- AI Working Journal.



&#x20;17. Conclusion



The application demonstrates a working full-stack claim tracking solution with server-side business validation, optimistic concurrency, audit history, asynchronous notification processing and customer-facing status visibility.



The implementation prioritizes correctness, maintainability and failure handling while documenting remaining production-readiness improvements.

## Automated Testing

| Test Suite | Passed | Failed |
|---|---:|---:|
| Backend (xUnit) | 67 | 0 |
| Frontend (Jasmine/Karma) | 27 | 0 |
| **Total** | **94** | **0** |

All 94 automated tests passed successfully.

Both the backend solution build and Angular production build completed successfully during local verification.

