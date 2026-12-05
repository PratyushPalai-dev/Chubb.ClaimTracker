Claim Status Tracker — Scoping and Assumptions



In Scope

========



1\. Claim status updates with server-side lifecycle validation, optimistic concurrency and audit history.

2\. Reliable asynchronous customer notifications using a persistent outbox, retry handling and an idempotent local messaging vendor stub.

3\. Adjuster dashboard for claim lookup, status updates, history and notification visibility.

4\. Customer claim tracker with accessible UI, loading and error handling.

5\. Required seed data, automated core-path tests, API contract, data model, ADR, AI Working Journal and local setup documentation.



Out of Scope

============



1\. Authentication, authorization infrastructure and deployment pipelines.

2\. New claim registration and reopening terminal claims.

3\. Real messaging vendor integration and external message brokers.

4\. Delivery outcome webhooks and advanced production-scale infrastructure.



Business Assumptions

=====================



1\. Adjuster identity is supplied through a request header.

2\. Status transitions follow Appendix A. Rejection reasons and required-document details are captured when applicable.

3\. Settled and Rejected are terminal statuses.

4\. Notification failures do not roll back successful claim updates.

5\. Missing valid contact details result in a visible notification failure.

6\. The initial Lodged acknowledgement is represented by a seeded notification because claim creation is outside the proposed scope.

7\. Customer data is refreshed through periodic polling.



Technical Approach

=================





I am going to Use ASP.NET Core Web API (.NET 8), Angular 17, EF Core 8 and SQL Server with a lightweight three-tier architecture and transactional outbox. SQL Server is selected based on existing development experience, transactional consistency and native RowVersion support for optimistic concurrency. Prioritize a working vertical slice within the five-hour assessment limit.



Final Technology Stack

========================

In this project I am using 



Technology	       Selection

Backend	               ASP.NET Core Web API (.NET 8)

Frontend	       Angular 17

Database	       SQL Server

ORM	                EF Core 8

Database Approach	Code First

Architecture	        3-Tier Architecture

Concurrency Handling	RowVersion

Notification Pattern	Transactional Outbox

Background Processing	BackgroundService

API Documentation	Swagger

Unit Testing	        xUnit

Version Control	        Git



