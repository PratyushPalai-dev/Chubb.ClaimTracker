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

