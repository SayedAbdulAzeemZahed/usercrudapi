# UserCrudApi

ASP.NET Core 8 user/role/employee management API with Local, Google and Microsoft JWT
authentication.

## Description

UserCrudApi is a backend REST API providing CRUD management of users, roles,
role-privileges, employees, employee types, and departments, secured with JWT bearer
authentication that supports three independent login policies: a local username/password
policy, and OAuth-style Google and Microsoft identity policies, each issuing its own JWT
with its own signing key, issuer, and audience.

It is the backend counterpart to the `usercrudui` Angular front end.

## Tech Stack

- .NET 8 / ASP.NET Core Web API
- Entity Framework Core (SQL Server, code-first migrations)
- JWT Bearer authentication (`System.IdentityModel.Tokens.Jwt`)
- FluentValidation-style validators (`Validators/`)
- log4net for logging
- Docker (see `Dockerfile`)
- GitLab CI (see `.gitlab-ci.yml`)

## Features

- **Authentication** via three selectable policies: `Local`, `Google`, and `Microsoft`,
  each with its own JWT secret, issuer, and audience configured in `appsettings.json`
- **Users, Roles, and Privileges** — role-based access control with a role/privilege
  mapping layer
- **Employees and Departments** — employee records linked to departments and employee
  types, with role mappings
- Swagger/OpenAPI exploration for the API surface (standard ASP.NET Core setup)

## Architecture

- **Controllers** (`Controllers/`) expose REST endpoints, including `LoginController`
  for the three authentication policies.
- **Models** (`Models/`) define the EF Core entities (User, Role, Privilege, Employee,
  Department, EmployeeType, and their relations).
- **Data** (`Data/`) contains the `DbContext` and seed configuration
  (`Data/Config/UserConfig.cs`) used by EF Core migrations.
- **Migrations** (`Migrations/`) contain the EF Core code-first migration history that
  builds up the schema: users, roles, role-privileges, departments, employees, employee
  types, and their foreign keys.
- **Validators** (`Validators/`) contain request validation logic.

## Getting Started

### Prerequisites

- .NET 8 SDK
- SQL Server (local instance or container)

### Installation

```bash
# restore dependencies
dotnet restore

# apply EF Core migrations to create the database schema
dotnet ef database update

# run the API
dotnet run
```

### Docker

```bash
docker build -t usercrudapi .
docker run -p 8080:8080 usercrudapi
```

## Configuration

All configuration lives in `appsettings.json` (and `appsettings.Development.json` for
local overrides). None of the values committed to this repository are real secrets —
replace every placeholder below with your own values before deploying:

- `ConnectionStrings:UserCrudApiConnection` — SQL Server connection string; replace
  `<YOUR_SQL_SERVER_INSTANCE>` with your own server/instance name
- `PolicyUsers:Local|Google|Microsoft:Username/Password` — demo credentials for each
  login policy; replace the `<PASSWORD_PLACEHOLDER>` values with your own
- `JWTSecretforGoogle`, `JWTSecretLocal`, `JWTSecretMicrosoft` — JWT signing keys (one
  per policy); replace `<JWT_SIGNING_KEY_MIN_64_BYTES_CHANGE_ME>` with a strong,
  randomly generated secret of at least 64 bytes for each
- `GoogleAudience`, `MicrosoftAudience`, `LocalAudience`, `GoogleIssuer`,
  `MicrosoftIssuer`, `LocalIssuer` — JWT issuer/audience values per policy

In a real deployment these values should come from environment variables, user secrets,
or a secret manager (e.g. Azure Key Vault) rather than being committed to source control.

## Project Context

This is a personal portfolio project demonstrating a multi-policy JWT authentication
setup on top of a typical role-based user/employee management API, built with ASP.NET
Core 8 and EF Core.

## Author

Sayed Abdul Azeem Zahed
