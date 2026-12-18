# 🐾 PawCare — Veterinary Clinic Management System

[![ASP.NET Core MVC](https://img.shields.io/badge/ASP.NET_Core-MVC-512BD4?logo=dotnet&logoColor=white)](https://learn.microsoft.com/aspnet/core/mvc/overview)
[![C#](https://img.shields.io/badge/C%23-C%23-239120?logo=csharp&logoColor=white)](https://learn.microsoft.com/dotnet/csharp/)
[![Entity Framework Core](https://img.shields.io/badge/Entity_Framework-Core-512BD4)](https://learn.microsoft.com/ef/core/)
[![SQL Server](https://img.shields.io/badge/Database-SQL_Server-CC2927?logo=microsoftsqlserver&logoColor=white)](https://learn.microsoft.com/sql/sql-server/)
[![Bootstrap](https://img.shields.io/badge/UI-Bootstrap_5-7952B3?logo=bootstrap&logoColor=white)](https://getbootstrap.com/)

## 🎬 Video Demo - https://youtu.be/22-TGHUU9zY

Watch a complete demonstration of PawCare, including pet management,
appointment booking, administration, search, filtering, and pagination.

PawCare is a web application built with ASP.NET Core MVC for organizing veterinary visits, managing pet profiles, and maintaining a catalogue of veterinary procedures.

Pet owners can manage their pets and appointments from a personal dashboard, while administrators can oversee users, pets, appointments, and procedures through a dedicated administration area. The project demonstrates layered application design, generic data access, reflection, dependency injection, Identity-based access control, and reusable pagination.

[Repository](https://github.com/Marinel10/PawCare) · [License](LICENSE)

## 📖 Overview

- [Features](#-features)
- [Roles and access](#-roles-and-access)
- [Technology stack](#-technology-stack)
- [Architecture](#-architecture)
- [Database model](#-database-model)
- [Getting started](#-getting-started)
- [Using the application](#-using-the-application)
- [Validation and security](#-validation-and-security)
- [Testing](#-testing)
- [Development workflow](#-development-workflow)
- [Roadmap](#-roadmap)
- [License](#-license)

## ✨ Features

### 🐶 Pet owner portal

| Module | Functionality |
| --- | --- |
| Authentication | Account registration, login and logout through ASP.NET Core Identity |
| My Pets | Create pet profiles, view details, edit existing records and search for pets by name, species or breed |
| My Appointments | Book veterinary visits, view appointment details, edit or cancel eligible appointments |
| Appointment filters | Search by pet, procedure or reason; filter by date and status |
| Pagination | Server-side pagination of appointment results, with active filters retained when changing pages |

Pet profiles include a name, species, breed (when applicable), gender, date of birth and an image URL.

Appointments have a defined start and end time and are associated with a pet and veterinary procedures. Supported statuses include Pending, Confirmed, Completed and Cancelled. Eligible confirmed appointments are updated to Completed when their end time has passed.

### 🛡️ Administration portal

The Admin Area provides a dedicated dashboard and management pages for administrative operations.

| Module | Functionality |
| --- | --- |
| User Management | Management of registered user accounts |
| Pet Management | View and search all pets, inspect details, edit records, filter by active/deleted status, perform soft deletion, restore deleted pets and permanently delete eligible records |
| Appointment Management | Review and manage veterinary appointments |
| Procedure Management | Create, list, search, view, edit and delete veterinary procedures, including their descriptions and prices |

### ♻️ Record lifecycle

Pets support soft deletion, allowing deleted records to remain in the database until an administrator restores them or permanently removes them. Permanent deletion is an explicit action and should respect related records.

Procedures use standard CRUD operations and do not implement soft deletion. Deletion requires confirmation and must respect database relationships.

### 🎨 Shared interface and usability

- Search fields and filters that can be combined.
- Clickable status filters with visual indications of the selected state.
- Server-side pagination for My Appointments and administrative Pet Management.
- Reusable delete confirmation modal for supported administrative operations.
- Success and error feedback using TempData and SweetAlert2.
- Bootstrap-based responsive layouts and Bootstrap Icons.
- Page-specific CSS through Razor CSS isolation.
- Empty states and controls for clearing active filters.

## 🎯 Roles and access

| Capability | Guest | Pet owner | Administrator |
| --- | :---: | :---: | :---: |
| Public pages and authentication | ✓ | ✓ | ✓ |
| Manage personal pet profiles | — | ✓ | — |
| Book and manage personal appointments | — | ✓ | — |
| Access the administration area | — | — | ✓ |
| Manage users, pets and appointments administratively | — | — | ✓ |
| Restore or permanently delete pets | — | — | ✓ |
| Manage veterinary procedures | — | — | ✓ |

This table describes the primary responsibilities of each role. Protected operations must enforce authorization on the server, not merely hide controls in the user interface. Pet owners are scoped to their own records.

### 👤 Guest and authenticated user

A guest can browse public pages and register or sign in. An authenticated pet owner can manage personal pet profiles and eligible appointments. Ownership checks prevent users from accessing or changing another user's records merely by changing an identifier in a URL.

### 🛡️ Administrator role (`Admin`)

PawCare uses ASP.NET Core Identity role-based authorization to separate administrative actions from ordinary pet-owner operations.

- The dedicated `Admin` MVC Area groups administrative controllers and views separately from public and user-facing pages.
- A shared `BaseAdminController` provides the basis for protecting administrative controllers.
- Administrative actions include managing accounts, pets, appointments and the procedure catalogue.
- Administrators can work with soft-deleted pet records and perform restoration or explicit permanent deletion.
- Administrative privileges are determined on the server using the authenticated user's role; they are not trusted from a submitted form or a JavaScript variable.
- The Infrastructure layer includes admin redirect middleware for administrative navigation.

A role-aware interface complements these checks, but hiding an action button does not replace server-side authorization.

## 🛠️ Technology stack

| Layer | Technologies |
| --- | --- |
| Backend | C#, ASP.NET Core MVC, LINQ, asynchronous programming |
| Persistence | Entity Framework Core, SQL Server / SQL Server LocalDB |
| Authentication and authorization | ASP.NET Core Identity, roles and ownership checks |
| Presentation | Razor Views, Razor Tag Helpers, HTML, CSS, Bootstrap 5 |
| Client-side interactions | JavaScript, Bootstrap Icons, SweetAlert2 |
| Architecture | Layered architecture, Dependency Injection, Reflection, Generic Repository Pattern, service contracts, DTOs and ViewModels |
| Source control | Git, GitHub, feature branches and pull requests |

The project files define the exact target framework and package versions.

## 🏗️ Architecture

PawCare separates the presentation, business logic and data-access responsibilities across multiple projects.

```text
PawCare/
├── PawCareApp/              # MVC web application and entry point
├── PawCare.ViewModels/      # Presentation models
├── PawCare.Services.Core/   # Business logic and service contracts
├── PawCare.Services.Data/   # Request and response DTOs, paged results
├── PawCare.Data/            # EF Core persistence and repositories
├── PawCare.Data.Models/     # Domain entities
├── PawCare.Infrastructure/  # Shared infrastructure and middleware
├── PawCare.GCommon/         # Constants, validation rules and messages
├── LICENSE
└── README.md
```

### 🔄 Request flow

```mermaid
flowchart TD
    U[Browser] <--> V[Razor Views and ViewModels]
    V <--> C[MVC Controllers / Admin Area]
    C <--> S[Service Contracts and Business Logic]
    S --> R[Generic Repository]
    R --> E[Entity Framework Core]
    E <--> D[(SQL Server)]
    C <--> T[Request / Response DTOs]
    T <--> S
```

Controllers coordinate HTTP requests and map models between layers. Services handle business rules, filtering, ownership checks and persistence operations through repositories. Domain entities represent database records, while DTOs and ViewModels shape data for specific use cases.

### 🧩 Reusable components

| Component | Purpose |
| --- | --- |
| Generic repository | Consistent access to entities, tracked and read-only queries, and queries including soft-deleted records |
| Service contracts | Abstract business operations from controllers |
| Request/response DTOs | Transfer use-case-specific data between application layers |
| Strongly typed ViewModels | Prepare data for the UI, including filters and pagination where appropriate |
| PagedResult&lt;T&gt; | Return a page of records together with pagination metadata |
| PaginationViewModel | Reuse presentation-level pagination properties |
| Shared constants and messages | Centralize validation limits, notification keys and feedback text |
| Delete confirmation modal | Reuse confirmation behavior without duplicating markup and JavaScript |

### 🔍 Reflection and dependency injection

.NET Reflection provides a way to inspect types, interfaces and assemblies at runtime. In PawCare, reflection is part of the infrastructure and dependency-registration approach. It helps discover application types by convention and reduces repetitive configuration.

The architectural goal is to keep registration concerns away from controllers and business logic. Controllers receive service contracts through constructor injection; services receive their required repository dependencies in the same way.

The exact assembly scanning rules and service lifetimes are defined in the project's registration infrastructure. The diagram below illustrates the approach rather than prescribing a particular registration method.

```mermaid
flowchart LR
    A[Application assemblies] --> B[Reflection / type discovery]
    B --> C[DI registration]
    C --> D[Service contracts and implementations]
    D --> E[Controller constructor injection]
```

This supports extensibility and reduces coupling between MVC controllers and concrete services.

### 📦 Generic Repository Pattern

PawCare uses a generic repository to centralize entity persistence and query construction. Instead of duplicating direct DbContext access in multiple services, business logic works through a reusable repository abstraction.

```mermaid
flowchart LR
    S[Pet / Appointment / Procedure Service] --> R[Generic Repository]
    R --> E[EF Core DbContext and DbSet]
    E --> D[(SQL Server)]
```

| Repository operation | Purpose |
| --- | --- |
| `All()` | Build a query for normal entity access, including tracked entities for updates |
| `AllAsNoTracking()` | Build a read-only query without EF Core change tracking |
| `AllWithDeleted()` | Query records including soft-deleted entities for authorized operations such as restoration or permanent deletion |
| `AllWithDeletedAsNoTracking()` | Read active and deleted records for administrative lists |
| Add / delete / save operations | Centralize persistence operations behind the repository abstraction |

The repository exposes composable queries, allowing services to apply ownership checks, search, filters, projections, stable ordering and pagination before executing a query. Global query filters help exclude soft-deleted records from normal access; administrative operations intentionally bypass those filters where required.

**Important:** The repository is a data-access abstraction, not an authorization boundary. Services and controllers must still enforce access rules. Permanent removal must respect entity relationships.

### 🔎 Search, filtering and pagination

Queries are scoped to authorized records before applying search and filters. For paginated lists, the application counts matching records, applies stable ordering, and uses EF Core's `Skip()` and `Take()` to retrieve only the requested page.

The default page size is six records. Search and status/date filters are preserved when navigating between pages, and applying a new filter returns the user to the first page.

## 🗃️ Database model

The following conceptual ER diagram shows the main entities and their relationships. It is intentionally simplified; entity configurations and migrations are the source of truth for the complete schema.

```mermaid
erDiagram
    IdentityUser ||--o{ Pet : owns
    Species ||--o{ Pet : categorizes
    Breed o|--o{ Pet : describes
    Pet ||--o{ Appointment : has
    Appointment ||--o{ AppointmentProcedure : includes
    Procedure ||--o{ AppointmentProcedure : referenced_by

    IdentityUser {
        string Id PK
    }
    Pet {
        int Id PK
        string OwnerId FK
        string Name
        bool IsDeleted
    }
    Species {
        int Id PK
        string Name
    }
    Breed {
        int Id PK
        string Name
    }
    Appointment {
        int Id PK
        int PetId FK
        datetime StartTime
        datetime EndTime
        datetime CreatedOn
        string Reason
        enum Status
    }
    AppointmentProcedure {
        int AppointmentId FK
        int ProcedureId FK
    }
    Procedure {
        int Id PK
        string Name
        string Description
        decimal Price
    }
```

- A user can own multiple pets.
- A pet can have multiple appointments.
- Species and breed describe pets.
- Appointments and procedures are associated through an appointment-procedure linking entity.

## 🚀 Getting started

### Prerequisites

- Git
- The .NET SDK specified by the web application's project file
- SQL Server or SQL Server LocalDB
- Visual Studio with ASP.NET and web development support, or another compatible IDE
- EF Core CLI tools compatible with the project's EF Core version, if applying migrations from the terminal

### 1. Clone the repository

```bash
git clone https://github.com/Marinel10/PawCare.git
cd PawCare
```

### 2. Configure the database

Store development credentials in .NET User Secrets or another secure local configuration source. Do not commit credentials to the repository.

From the repository root, an example configuration for Windows SQL Server LocalDB is:

```bash
dotnet user-secrets init --project PawCareApp
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=(localdb)\MSSQLLocalDB;Database=PawCareDb;Trusted_Connection=True;TrustServerCertificate=True" --project PawCareApp
```

If User Secrets are already initialized, skip the initialization step. Adapt the connection-string key to match the key read by the application, and use the database settings appropriate for your own SQL Server environment.

### 3. Restore packages

```bash
dotnet restore PawCareApp
```

### 4. Apply migrations

From the repository root, run:

```bash
dotnet ef database update --project PawCare.Data --startup-project PawCareApp
```

If multiple DbContext types are configured, specify the appropriate context using `--context <ContextName>`. Use the actual migration project and context names in the checkout.

## 4. Apply migrations🌱 Database seeding and initial administrator
PawCare includes database seeding to initialize data for use in a fresh development database. The seed configurations and migrations in the checkout define the actual dataset and preserve the relationships between entities.



## 🛡️ Creating an administrator account — development example
Configure a new, locally controlled administrator email and a unique password with 
`.NET User Secrets:`
`
```bash
dotnet user-secrets set "AdminSeed:Email" "admin@example.test" --project PawCareApp
dotnet user-secrets set "AdminSeed:Password" "<your-unique-strong-password>" --project PawCareApp`
```

Replace the placeholder password with your own value. Neither real administrator passwords nor production credentials belong in a public repository.

Ensure the existing Identity configuration supports roles. When using AddDefaultIdentity<TUser>(), add .AddRoles<IdentityRole>() to its builder if roles are not already configured.


### 5. Build and launch

```bash
dotnet build PawCareApp
dotnet run --project PawCareApp
```

Open the local address displayed in the terminal. The port depends on the application's launch configuration.

Administrator access requires an account assigned to the application's administrator role through its configured setup or provisioning process. Do not publish administrator credentials in the README.

## 🧭 Using the application

### Pet owner workflow

1. Register an account or sign in.
2. Open **My Pets** and add a pet profile.
3. Open **My Appointments** and book a veterinary visit for your pet.
4. Review the scheduled visit and use the available edit or cancel actions.
5. Search and filter records, and navigate between pages of results.

### Administrator workflow

1. Sign in with an authorized administrator account.
2. Open the Admin Dashboard.
3. Select User, Pet, Appointment or Procedure Management.
4. Use the available search, filters and record management actions.
5. Confirm destructive operations and review the resulting notification.

## 🔐 Validation and security

The application is designed around the following safeguards:

- Identity-based authentication and role-based authorization for administrative routes.
- Ownership checks when accessing user-specific pets and appointments.
- Server-side validation of submitted models using data annotations and business rules.
- Anti-forgery validation for protected state-changing forms.
- Explicit confirmation for destructive actions.
- Soft deletion for pets, with separate restoration and permanent deletion operations.
- Centralized error messages and validation constants.
- Secure local configuration for database credentials.

Permanent deletion must respect database relationships. Confirmation dialogs are a usability measure, not a substitute for authorization, input validation or referential integrity.

## 🌱 Development workflow

PawCare uses feature branches and pull requests to organize incremental changes.

```bash
git switch main
git pull origin main
git switch -c feature/my-feature

# Implement and review changes
git status
git add .
git diff --cached --stat
git commit -m "feat: describe the change"
git push -u origin feature/my-feature
```

Open a pull request against `main`. Review the changes, run the relevant checks and merge when ready. Keep secrets, IDE-local files and generated build output out of source control.

## 🔮 Roadmap

Potential future improvements:

- Automated unit and integration test coverage.
- More comprehensive appointment availability and scheduling conflict detection.
- Email or scheduled appointment reminders.
- Expanded veterinary medical records and procedure history.
- Dedicated veterinarian workflows.
- Extend reusable pagination to additional management lists.
- Add a curated screenshot gallery and deployment documentation.

These items describe possible future work rather than features already delivered.

## 📜 License

This repository is licensed under the [Apache License 2.0](LICENSE).

## 👨‍💻 Author

**Marinel10** — [GitHub profile](https://github.com/Marinel10)

Repository: [Marinel10/PawCare](https://github.com/Marinel10/PawCare)
