\# AI Working Journal — Claim Status Tracker



\## AI Tool Used



CLAUDE



\## Interaction 1 — Requirement Analysis and Implementation Approach



\### What I Asked



After reviewing the assessment requirements, business rules and architectural options, I consulted AI to evaluate the implementation approach, technical alternatives and potential challenges.



\### What I Accepted



\- Lightweight three-tier architecture with separation of concerns.

\- Server-side claim status transition validation.

\- Optimistic concurrency control.

\- Transactional outbox pattern for reliable notifications.

\- Asynchronous notification processing.



\### What I Challenged



\- Whether microservices were necessary for the given business requirements.

\- Whether the proposed features aligned with the assessment scope and time constraints.

\- Whether additional infrastructure would introduce unnecessary complexity.



\### What I Overrode



\*\*Database Selection\*\*



AI initially recommended SQLite. I selected SQL Server instead.



\*\*Frontend Framework Version\*\*



AI initially recommended Angular 18. I selected Angular 17 based on my existing development environment.



\### Reasoning



\*\*SQL Server\*\*



SQL Server is already available in my development environment, and I have hands-on experience with SQL Server and EF Core. Its native RowVersion support provides a straightforward mechanism for optimistic concurrency control. The additional database setup required by the evaluator will be documented in the README.



\*\*Angular 17\*\*



Angular 17 supports the frontend requirements of this assessment. Using the existing development environment avoids unnecessary framework upgrades and reduces setup time.



\*\*Three-Tier Architecture\*\*



A lightweight three-tier architecture provides separation of concerns, maintainability and testability without introducing unnecessary distributed system complexity. This approach is appropriate for the assessment scope and time constraints.

## Phase 3 – Backend Development

### What I Developed

* Claim lifecycle management APIs using ASP.NET Core Web API.
* Repository and Unit of Work patterns for data access.
* Business rules for claim status transitions.
* Optimistic concurrency using SQL Server RowVersion.
* Audit history for claim status changes.
* Transactional outbox for customer notifications.
* Centralized exception handling using IExceptionHandler.



### What I Asked Claude

* Separate APIs for adjuster and customer claim tracking.
* How can claim status changes, audit history and notification records be persisted within a single transaction?
* How can dependency injection registrations be organized separately for each layer?
* What scenarios should be considered when testing claim lifecycle APIs and notification failures?

### Technical Decisions and AI Feedback

* Accepted RowVersion-based optimistic concurrency to prevent silent overwrites.
* Preferred Repository and Unit of Work over direct DbContext access from the business service.
* Accepted the transactional outbox approach to maintain data consistency and support asynchronous notification processing.
* Preferred separate dependency injection registration classes to improve maintainability.

### Validation

Manually tested API responses using Swagger, including valid and invalid status transitions, mandatory rejection reasons, concurrency conflicts, audit history, notification outbox creation and missing customer contact scenarios.

### \---

### 

\## Phase 4 — Reliable Notification Processing



\### Development Activities



\- Implemented the messaging vendor interface and local vendor stub.

\- Implemented persistent vendor message receipts.

\- Implemented notification processing using BackgroundService.

\- Configured exponential retry backoff and Retry-After handling.

\- Implemented persistent idempotency keys and retry deadlines.

\- Implemented notification failure handling for missing customer contact details.



\### AI Interactions



\*\*What I asked:\*\*



\- How can notifications be processed asynchronously without affecting claim status updates?

\- How can notification retries be implemented without generating duplicate messages?

\- How can the messaging vendor simulate HTTP 503, HTTP 429 and variable response latency?

\- How can a singleton background service consume scoped business services?



\*\*What I accepted:\*\*



\- Database-backed transactional outbox.

\- BackgroundService with IServiceScopeFactory.

\- Persistent notification idempotency keys.

\- Exponential retry backoff.

\- Persistent vendor message receipts.

\- A 23-hour retry window within the vendor's 24-hour idempotency period.



\*\*What I challenged or overrode:\*\*



During vendor failure testing, AI initially suggested using an unconditional `if (true)` statement to force HTTP 503 responses.



I challenged this approach because it could introduce unreachable code warnings. Instead, the existing random failure condition was temporarily adjusted to simulate consistent vendor failure.



I also requested step-by-step implementation and database verification rather than accepting the entire notification implementation without testing.



\### Verification



\- Verified pending notification records in SQL Server.

\- Verified notification retry counts and scheduled retry timestamps.

\- Verified that claim status updates succeeded during a simulated vendor outage.

\- Observed previously pending notifications reaching Sent after vendor recovery.

\- Verified failed notification records for a customer without valid contact details.



\### Learning and Trade-offs



The transactional outbox provides durability without introducing an external messaging broker.



However, the current implementation assumes a single notification worker instance. Distributed processing would require additional coordination.



\---



\## Phase 5 — Angular Frontend Development



\### Development Activities



\- Created an Angular 17 standalone application.

\- Configured Angular Material and application routing.

\- Implemented shared models, enumerations and API services.

\- Implemented centralized HTTP error handling.

\- Developed the adjuster claim management dashboard.

\- Implemented claim status updates and concurrency conflict handling.

\- Developed audit history and notification monitoring views.

\- Developed the customer-facing claim tracking portal.

\- Implemented automatic polling, manual refresh and data freshness indicators.



\### AI Interactions



\*\*What I asked:\*\*



\- How should the Angular application be organized?

\- How can valid claim transitions be displayed dynamically?

\- How can HTTP 409 concurrency conflicts be handled?

\- How can audit history and notification records be retrieved together?

\- How can customer claim information be refreshed without overlapping API requests?

\- How can existing claim information be preserved during network failures?



\*\*What I accepted:\*\*



\- Standalone Angular components.

\- Feature-based folder organization.

\- Reactive forms for validation.

\- RxJS forkJoin for loading audit history and notifications.

\- switchMap for changing the active customer claim.

\- exhaustMap to prevent overlapping polling requests.

\- takeUntilDestroyed for subscription cleanup.

\- Thirty-second customer polling.

\- Fifteen-second request timeout.

\- Explicit loading, error and conflict states.



\*\*What I challenged or overrode:\*\*



I selected Angular 17 rather than changing to a newer Angular version during the assessment.



During frontend integration, the initial search form submission did not behave as expected. I reported the issue and requested a direct button-click implementation. The revised approach successfully retrieved claim information.



I requested verification of each major UI feature before continuing to the next development activity.



I retained a straightforward component-based state management approach rather than introducing additional state management infrastructure.



\### Verification



\- Verified claim search and status display.

\- Verified successful claim status updates.

\- Verified audit history and notification visibility.

\- Tested concurrent updates using two browser tabs.

\- Observed the concurrency conflict message and refresh functionality.

\- Verified the customer-facing claim progress display.



\### Identified Improvements



\- Frontend validation for Awaiting Documents should match backend validation.

\- An initial HTTP 404 currently does not terminate customer polling.

\- Formal accessibility verification and additional browser-based network testing remain outstanding.

\- Customer progress is inferred from the current lifecycle status rather than complete historical events.



\---



\## Phase 6 — Automated Testing



\### Development Activities



Implemented backend unit tests using xUnit and Moq.



Implemented frontend tests using Jasmine and Karma.



\### AI Interactions



\*\*What I asked:\*\*



\- Which business rules and failure scenarios should receive automated test coverage?

\- How can repositories and Unit of Work dependencies be mocked?

\- How can optimistic concurrency exceptions be tested?

\- How can transient vendor failures and retry policies be tested?

\- How can Angular HTTP services and standalone components be tested?

\- How can customer polling be tested without waiting for actual polling intervals?



\*\*What I accepted:\*\*



\- Mock-based backend unit testing.

\- Separate test classes for business rules, claim services, notification processing and retry policies.

\- HttpTestingController for Angular API service tests.

\- Jasmine service spies for component tests.

\- fakeAsync and tick for polling tests.



\*\*What I challenged or corrected:\*\*



I supplied the actual implementation files so that AI-generated tests matched existing service interfaces, method names, namespaces and DTOs.



The customer tracking component uses CustomerClaimService rather than ClaimService. The generated tests were adjusted to use the actual dependency.



When Jasmine test declarations were not recognized, I reported the compilation issue and applied the required Jasmine type configuration.



I executed the tests locally rather than treating generated test code as evidence of successful execution.



\### Test Results



| Test Suite | Passed Tests |

|---|---:|

| Backend xUnit | 67 |

| Angular ClaimService | 8 |

| Angular ClaimManagementComponent | 6 |

| Angular ClaimTrackingComponent | 8 |

| Total | 89 |



These results represent the targeted automated test suites.



\### Testing Limitations



\- Mock-based tests do not independently prove database transaction atomicity.

\- Actual simultaneous database transactions require additional integration testing.

\- End-to-end vendor duplicate prevention and rate limiting require further verification.

\- The complete Angular test suite has not been verified.



\---



\## Phase 7 — Production Build and Git Management



\### Development Activities



\- Executed the Angular production build.

\- Identified component stylesheet budget errors.

\- Adjusted Angular component stylesheet budgets.

\- Reviewed Git changes and maintained incremental commits.



\### AI Interactions



\*\*What I asked:\*\*



\- Why was the Angular production build failing?

\- How can stylesheet budget errors be resolved?

\- How can unexpected changes in a TypeScript file be inspected before committing?



\*\*What I accepted:\*\*



\- Increasing the component stylesheet warning budget to 10 KB and error budget to 15 KB.

\- Retaining the existing initial application bundle budget.

\- Using git diff to inspect changes.

\- Using git diff -w to distinguish whitespace changes from application logic changes.



\### Trade-offs



Increasing the stylesheet budget resolves the configured build restriction but does not optimize CSS size.



CSS refactoring was deferred in favor of completing the required assessment deliverables.



\---



\## Phase 8 — Technical Documentation



\### Development Activities



\- Prepared the project README.

\- Documented API endpoints and contract evolution.

\- Documented the database model and entity relationships.

\- Created an Architecture Decision Record for the transactional outbox.



\### AI Interactions



\*\*What I asked:\*\*



\- How should the project setup and execution instructions be documented?

\- How should API contracts and database entities be documented?

\- Which architectural decision should be recorded in the ADR?

\- How should technical limitations and future improvements be communicated?



\*\*What I accepted:\*\*



\- Markdown-based technical documentation.

\- Explicit documentation of rejected architectural alternatives.

\- Separation of implemented functionality from future enhancements.

\- Transparent reporting of testing limitations.

\- Transactional outbox as the primary architectural decision.



\### Outstanding Dependency



The supplied assessment brief references Appendix C for a peer design review, but the actual design proposal was not included.



A source-specific review cannot be completed accurately without the proposal.



\---



\## Final Reflection on AI-Assisted Development



ChatGPT was used extensively throughout the assessment as a development, architecture, debugging, testing and documentation assistant.



AI assisted with generating implementation code, explaining architectural patterns, preparing automated tests and drafting technical documentation.



My responsibilities included directing the implementation, selecting technologies, reviewing suggestions, integrating code into the local application, reporting errors, executing tests, inspecting database records and maintaining Git commits.



AI accelerated implementation and reduced the time required to investigate technical issues. However, generated suggestions were not always directly compatible with the existing application.



The development process demonstrated the importance of:



\- Providing actual source code before generating dependent implementations.

\- Validating AI-generated code through compilation and execution.

\- Challenging suggestions that introduce unnecessary complexity or warnings.

\- Distinguishing unit test coverage from integration-level verification.

\- Reviewing Git changes before committing.

\- Documenting known limitations rather than overstating production readiness.



The final solution reflects AI-assisted implementation combined with developer-directed integration, validation and technical decision-making.

---

## Phase 9 — Final Verification and Test Corrections

### Development Activities

- Verified Git repository synchronization.
- Verified database connectivity, migrations and seed data.
- Successfully built the backend solution.
- Executed all 67 backend unit tests.
- Corrected outdated Angular-generated unit tests.
- Successfully executed the complete Angular test suite.
- Verified the Angular production build.

### AI Interactions

**What I asked:**

- How can missing ActivatedRoute and HttpClient dependencies be resolved during Angular unit testing?
- How can the complete Angular test suite be verified?
- How can accidentally overwritten test files be identified using Git?

**What I accepted:**

- Using provideRouter for AppComponent tests.
- Using HttpClientTestingModule for CustomerClaimService tests.
- Updating outdated assertions to match the actual application.
- Reviewing modified files using git status and git diff.

### Final Test Results

| Test Suite | Passed | Failed |
|---|---:|---:|
| Backend xUnit | 67 | 0 |
| Angular Jasmine/Karma | 27 | 0 |
| Total | 94 | 0 |

All automated tests passed without skipping or removing tests.

### Remaining Limitations

- Database transaction atomicity requires integration-level testing.
- End-to-end vendor idempotency and rate limiting require further verification.
- Formal accessibility verification remains outstanding.
- Appendix C was unavailable for the peer design review.

No production business logic was modified during these test corrections.

