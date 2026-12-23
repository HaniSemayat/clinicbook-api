# ClinicBook

### Clinic Appointment Booking and Management System

ClinicBook is a RESTful backend application built with **C# and ASP.NET Core Web API (.NET 8)**. It provides a foundation for managing clinic doctors, viewing appointment availability, booking appointments, and controlling access to appointment operations.

The project focuses on backend development, clean architecture, validation, authentication, authorization, and API documentation.

---

## 1. Project Objectives

ClinicBook aims to:

- Simplify the process of finding doctors and booking clinic appointments.
- Provide a structured API for managing doctor and appointment information.
- Protect user accounts and restricted operations.
- Prevent conflicting appointment bookings.
- Apply consistent validation and error handling.
- Provide interactive API documentation through Swagger/OpenAPI.

## 2. Technology Stack

| Technology | Purpose |
|---|---|
| C# | Main programming language |
| .NET 8 | Development platform |
| ASP.NET Core Web API | REST API framework |
| JWT Bearer | Authentication |
| PasswordHasher | Secure password hashing |
| Swagger / OpenAPI | API documentation and exploration |
| Swashbuckle | Swagger integration |
| Git and GitHub | Version control |
| PowerShell | Development and API testing |

## 3. Architecture and Project Structure

The application uses a layered structure to separate HTTP handling, business logic, data access, and application models.

```text
clinicbook-api/
│
├── ClinicBook.sln
├── README.md
│
├── docs/
│   ├── srs.md
│   ├── api-design.md
│   ├── logging-policy.md
│   ├── openapi.json
│   └── ClinicBook.postman_collection.json
│
└── src/
    ├── ClinicBook.Api/
    │   ├── Controllers/
    │   ├── Services/
    │   ├── Models/
    │   ├── DTOs/
    │   ├── Data/
    │   ├── Configuration/
    │   ├── Middleware/
    │   ├── Validation/
    │   ├── Mappers/
    │   └── Program.cs
    │
    └── ClinicBook.Playground/
```

**Architecture responsibilities:**

- **Controllers:** Handle HTTP requests and responses.
- **Services:** Implement application and business logic.
- **Models:** Represent the core clinic entities.
- **DTOs:** Define data exchanged through API requests and responses.
- **Data:** Provide access to application data.
- **Middleware:** Handle cross-cutting concerns such as request tracking, error handling, logging, and administrative API-key protection.
- **Validation:** Check incoming data and business requirements.

## 4. Implemented Features

### Doctor discovery

- Retrieve a paginated list of doctors.
- View individual doctor profiles.
- Filter doctors by specialization.
- View available appointment slots for a doctor.

### Patient accounts and authentication

- Register a new patient account.
- Log in using email and password.
- Receive a JWT access token after successful authentication.
- Retrieve the authenticated user's information.
- Store passwords as hashes rather than plain-text passwords.

Public registration creates Patient accounts only. Users cannot choose an elevated role during registration.

### Appointment management

- Book an available appointment.
- Retrieve appointment details.
- Retrieve appointments belonging to a patient.
- Update appointment status through authorized operations.
- Cancel eligible appointments.
- Enforce patient ownership checks.
- Prevent duplicate booking of a slot within the running application.

### Security and API infrastructure

- JWT Bearer authentication.
- Role-based authorization policies.
- Patient appointment ownership checks.
- Administrative API-key middleware.
- Consistent exception handling.
- Request ID tracking through `X-Request-ID`.
- Slow-request warnings.
- Privacy-conscious application logging.
- Swagger documentation with Bearer authentication support.

## 5. User Roles and Access

ClinicBook defines three application roles:

| Role | Intended responsibilities |
|---|---|
| Patient | Register, authenticate, book appointments, and manage personal bookings |
| Doctor | Access authorized appointment operations |
| Admin | Access administrative operations and management functionality |

**Current implementation notes:**

- Public registration creates Patient accounts.
- Doctor and Admin account provisioning is not yet implemented.
- Doctor profiles are not yet linked to authenticated Doctor accounts.
- Patient ownership checks are enforced for relevant appointment operations.
- The administrative status endpoint is protected using an API key rather than an Admin JWT role.

These distinctions are important because defining a role does not automatically provide a complete account-management workflow for that role.

## 6. Appointment Business Rules

The initial clinic operating rules are:

| Rule | Value |
|---|---|
| Appointment duration | 30 minutes |
| Operating days | Monday–Saturday |
| Opening time | 08:30 EAT |
| Closing time | 17:00 EAT |
| Cancellation deadline | At least 2 hours before appointment |

### Consultation fees

| Specialization | Fee |
|---|---:|
| General | 300 ETB |
| Pediatrics | 400 ETB |
| Gynecology | 500 ETB |
| Dermatology | 450 ETB |
| Cardiology | 600 ETB |

### Ethiopian phone number validation

The application supports the following formats:

- `09XXXXXXXX`
- `07XXXXXXXX`
- `+2519XXXXXXXX`
- `+2517XXXXXXXX`

## 7. API Endpoints

All main application endpoints use the `/api/v1` route prefix.

### Health

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/v1/health` | Check API availability |

### Authentication

| Method | Endpoint | Access |
|---|---|---|
| POST | `/api/v1/auth/register` | Public |
| POST | `/api/v1/auth/login` | Public |
| GET | `/api/v1/auth/me` | Authenticated |

### Doctors

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/v1/doctors` | List and filter doctors |
| GET | `/api/v1/doctors/{id}` | Retrieve a doctor |
| GET | `/api/v1/doctors/{id}/slots` | Retrieve a doctor's slots |

### Appointments

| Method | Endpoint | Access |
|---|---|---|
| POST | `/api/v1/appointments` | Patient |
| GET | `/api/v1/appointments/{id}` | Patient, Doctor, Admin |
| GET | `/api/v1/appointments/patient/{patientId}` | Patient, with ownership check |
| PATCH | `/api/v1/appointments/{id}/status` | Doctor, Admin |
| DELETE | `/api/v1/appointments/{id}` | Patient, Admin |

### Administration

| Method | Endpoint | Access |
|---|---|---|
| GET | `/api/v1/admin/status` | Admin API key |

The exact request and response schemas, parameters, and security definitions are available in the OpenAPI specification and Swagger UI.

## 8. Authentication

ClinicBook uses JSON Web Tokens (JWT) for authenticated API operations.

### Registration

Send a POST request to:

`/api/v1/auth/register`

A successful registration creates a Patient account.

### Login

Send a POST request to:

`/api/v1/auth/login`

A successful login returns an access token.

### Accessing protected endpoints

Include the token in the HTTP Authorization header:

```http
Authorization: Bearer YOUR_ACCESS_TOKEN
```

In Swagger UI:

1. Start the API.
2. Open Swagger.
3. Register or log in to obtain an access token.
4. Select **Authorize**.
5. Enter the access token.
6. Execute the protected endpoint.

Swagger is configured with an HTTP Bearer security scheme, so the `Bearer` prefix is handled by Swagger.

## 9. Prerequisites

Before running the project, install:

- Windows 10 or later.
- .NET 8 SDK.
- Git.
- PowerShell 5.1 or later.
- A code editor or IDE such as Visual Studio or Visual Studio Code (optional).

Verify the SDK installation:

```powershell
dotnet --version
```

## 10. Installation and Setup

### Step 1: Clone the repository

```powershell
git clone https://github.com/AddisTesfa/clinicbook-api.git

cd clinicbook-api
```

### Step 2: Restore dependencies

```powershell
dotnet restore
```

### Step 3: Configure environment variables

JWT signing keys and the administrative API key must be supplied through environment variables.

In PowerShell:

```powershell
$env:Jwt__SecretKey = "REPLACE-WITH-A-UNIQUE-SECRET-AT-LEAST-32-BYTES"
$env:ClinicBook__AdminApiKey = "REPLACE-WITH-A-STRONG-ADMIN-API-KEY"
```

Use strong, private values. Never commit real secrets, passwords, tokens, or API keys to Git.

These variables apply to the current PowerShell session.

### Step 4: Build the solution

```powershell
dotnet build ClinicBook.sln
```

### Step 5: Run the API

```powershell
dotnet run --project src/ClinicBook.Api
```

The configured HTTP development address is:

`http://localhost:5137`

## 11. Swagger and API Documentation

Once the API is running, open:

**Swagger UI:**
http://localhost:5137/swagger

The Swagger interface provides:

- Available API operations.
- Request parameters and schemas.
- Response information.
- Interactive API testing.
- JWT Bearer authorization support.

The exported OpenAPI specification is available at:

`docs/openapi.json`

## 12. API Testing

The API can be tested using:

- Swagger UI.
- PowerShell HTTP requests.
- Postman.

A Postman collection is provided at:

`docs/ClinicBook.postman_collection.json`

### Example: Check API health

```powershell
Invoke-RestMethod -Uri "http://localhost:5137/api/v1/health" -Method Get
```

### Example: Retrieve doctors

```powershell
Invoke-RestMethod -Uri "http://localhost:5137/api/v1/doctors" -Method Get
```

### Example: Check an unauthenticated protected request

```powershell
Invoke-WebRequest -Uri "http://localhost:5137/api/v1/auth/me" -Method Get
```

A request without a valid access token should receive `401 Unauthorized`.

## 13. Current Implementation Limitations

ClinicBook is an educational MVP and is not yet a production-ready clinic management system.

Current limitations include:

- User and appointment data are stored in memory.
- Data is reset when the API process restarts.
- Entity Framework Core and SQL Server persistence have not yet been implemented.
- Patient accounts are not connected to a persistent Patient database record.
- Doctor accounts and Doctor-to-user relationships are not implemented.
- Complete doctor-owned slot management is not yet available.
- The administrative endpoint currently uses API-key middleware.
- No frontend application is included.
- No automated test project is currently included in the solution.

The in-memory implementation supports development and demonstration, but it does not provide database-level concurrency guarantees across multiple application instances.

## 14. Future Improvements

Potential next development stages include:

- Entity Framework Core and SQL Server integration.
- Persistent user, doctor, patient, slot, and appointment relationships.
- ASP.NET Core Identity integration.
- Doctor account provisioning and ownership enforcement.
- Complete doctor availability management.
- Automated unit and integration tests.
- Appointment notifications.
- Online payment integration.
- Administrative reporting.
- Frontend integration.

## 15. Project Documentation

Additional project documentation:

| Document | Description |
|---|---|
| [Software Requirements Specification](docs/srs.md) | Functional requirements, user roles, and business rules |
| [API Design](docs/api-design.md) | Architecture, API conventions, and design decisions |
| [Logging Policy](docs/logging-policy.md) | Privacy-conscious logging and request tracking |
| [OpenAPI Specification](docs/openapi.json) | Exported API specification |
| [Postman Collection](docs/ClinicBook.postman_collection.json) | API request collection |

---

## 16. Project Status

ClinicBook is an actively developed backend project demonstrating practical ASP.NET Core Web API development, layered architecture, validation, JWT authentication, authorization, appointment business rules, middleware, and API documentation.

**Repository:** https://github.com/AddisTesfa/clinicbook-api

**Framework:** .NET 8

**Language:** C#

**Project Type:** RESTful Backend API

---

*Developed as a software engineering learning and implementation project.*
## Security Controls

ClinicBook includes JWT authentication, role-based endpoint authorization, patient ownership checks, authentication rate limiting, a 1 MB Kestrel request-body limit, and security response headers.

See [SECURITY.md](SECURITY.md) for security configuration, deployment guidance, implemented protections, and known limitations.

**Deployment note:** Replace development secrets, configure the production hostname, and use HTTPS before deployment.

### Appointment notifications

- Appointment booking, cancellation, and status changes trigger notification events.
- Email delivery is currently simulated through application logging.
- Notification templates encode dynamic HTML content.
- Appointment times are displayed using the East Africa Time offset.
- SMS delivery is not yet configured because patient phone numbers and an SMS provider are not implemented.
- Durable background delivery and retries remain future improvements.
