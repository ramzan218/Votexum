Votexum: Online Election System
Votexum is a robust, secure, and highly scalable Online Election System built with .NET 8/9 using Clean Architecture (Onion Architecture) and ASP.NET Core MVC. This project is designed to provide a transparent and efficient voting process while maintaining a strictly decoupled code structure for maximum maintainability.

 Architectural Excellence
Unlike standard CRUD applications, Votexum follows the Clean Architecture pattern to ensure the business logic is independent of external frameworks:

Domain Layer: The heart of the system containing Entities and Repository Interfaces.
Application Layer: Contains business Use Cases that orchestrate the flow of data.
Infrastructure Layer: Implements data persistence using Entity Framework Core and SQL Server.
Web Layer: A modern ASP.NET Core MVC interface for a seamless user experience.
 Key Features
Secure Authentication: Robust Sign-Up and Login workflows for voters and admins.
Election Management: Create, update, and manage elections with ease.
Candidate Registration: Manage candidate profiles and assign them to specific elections.
Real-time Vote Casting: Secure and instant vote recording logic.
Dynamic Dashboards: Overview of ongoing, upcoming, and completed elections.
Reporting System: Automated result calculation and reporting.
🛠️ Tech Stack
Framework: .NET Core (ASP.NET Core MVC)
Database: SQL Server
ORM: Entity Framework Core (Migration-based)
Design Pattern: Dependency Injection, Repository Pattern, Use Case Pattern
UI/UX: HTML5, CSS3, JavaScript, Bootstrap
