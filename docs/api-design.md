# ClinicBook API Design

## 1. Overview

ClinicBook is a RESTful backend API for managing clinic doctors, appointment availability, and patient bookings.

The application is built using C# and ASP.NET Core Web API on .NET 8.

The initial implementation will use sample in-memory data. Database persistence will be introduced in a later development stage.

## 2. Technology Stack

| Technology | Purpose |
|---|---|
| C# | Main programming language |
| .NET 8 | Application framework |
| ASP.NET Core Web API | HTTP API development |
| Swagger / OpenAPI | API documentation and testing |
| Git and GitHub | Version control and project hosting |
| PowerShell | Development and automation |

## 3. Architecture

The application will follow a simple layered architecture.

### 3.1 Controllers

Controllers receive HTTP requests, call the appropriate services, and return HTTP responses.

They should not contain complex business rules.

### 3.2 Services

Services contain the application's business logic.

Examples include doctor management, appointment scheduling, and booking rules.

### 3.3 Models

Models represent the main objects in the clinic system.

Examples include Doctor, Patient, and Appointment.

### 3.4 DTOs

Data Transfer Objects define the information accepted from clients and returned by the API.

They prevent internal application details from being exposed unnecessarily.

### 3.5 Data

The Data layer manages access to application data.

Initially, sample in-memory data will be used. A database will be integrated later.

## 4. Proposed Project Structure

```text
ClinicBook/
|
|-- ClinicBook.sln
|-- README.md
|-- docs/
|   |-- srs.md
|   |-- api-design.md
|
|-- src/
|   |-- ClinicBook.Api/
|   |   |-- Controllers/
|   |   |-- Services/
|   |   |-- Models/
|   |   |-- DTOs/
|   |   |-- Mappers/
|   |   |-- Data/
|   |   |-- Validation/
|   |   |-- Middleware/
|   |   |-- Common/
|   |   |-- Configuration/
|   |   |-- Authorization/
|   |   |-- Program.cs
|   |   |-- appsettings.json
|
|   |-- ClinicBook.Playground/
|
|-- tests/
    |-- ClinicBook.Tests/
```

Folders will be introduced gradually as their functionality is implemented.

## 5. API Conventions

### 5.1 Base Route

The API will use the following route prefix:

`/api/v1`

### 5.2 HTTP Methods

| Method | Purpose |
|---|---|
| GET | Retrieve information |
| POST | Create a resource or perform an action |
| PUT | Replace or update a resource |
| PATCH | Partially update a resource |
| DELETE | Remove a resource where permitted |

### 5.3 Response Format

Responses will use JSON.

Successful responses will return the appropriate HTTP status code and relevant data.

Errors will eventually follow a consistent structure containing an error code, message, and optional details.

## 6. Initial Day 51 Endpoints

The first implementation will provide three basic endpoints.

| Method | Endpoint | Purpose |
|---|---|---|
| GET | `/api/v1/health` | Check whether the API is running |
| GET | `/api/v1/doctors` | Retrieve a paginated list of doctors |
| GET | `/api/v1/doctors/{id}` | Retrieve one doctor by ID |

### 6.1 Health Endpoint

Returns information indicating that the API is operational.

Expected success status: `200 OK`.

### 6.2 List Doctors

Returns a paginated collection of sample doctors.

Supported query parameters:

- `page`: The requested page number.
- `pageSize`: The number of records per page.

Invalid pagination values should return `400 Bad Request`.

### 6.3 Get Doctor by ID

Returns the requested doctor when the ID exists.

If the doctor does not exist, the API returns `404 Not Found`.

## 7. Planned API Endpoints

The following endpoints represent the intended API direction. They will be implemented progressively.

### 7.1 Authentication

| Method | Endpoint | Purpose |
|---|---|---|
| POST | `/api/v1/auth/register` | Register a patient |
| POST | `/api/v1/auth/login` | Authenticate a user |

### 7.2 Doctors

| Method | Endpoint | Purpose |
|---|---|---|
| GET | `/api/v1/doctors` | List doctors |
| GET | `/api/v1/doctors/{id}` | Get doctor details |
| POST | `/api/v1/doctors` | Create doctor profile |
| PUT | `/api/v1/doctors/{id}` | Update doctor profile |
| PATCH | `/api/v1/doctors/{id}/status` | Activate or deactivate doctor |

### 7.3 Appointment Slots

| Method | Endpoint | Purpose |
|---|---|---|
| GET | `/api/v1/slots/available` | List available slots |
| POST | `/api/v1/slots` | Create an appointment slot |
| GET | `/api/v1/slots/my` | View a doctor's slots |
| PUT | `/api/v1/slots/{id}` | Update an eligible slot |
| DELETE | `/api/v1/slots/{id}` | Delete an eligible slot |

### 7.4 Appointments

| Method | Endpoint | Purpose |
|---|---|---|
| POST | `/api/v1/appointments/book/{slotId}` | Book an available slot |
| GET | `/api/v1/appointments/my` | View a patient's appointments |
| GET | `/api/v1/appointments/doctor` | View a doctor's appointments |
| PATCH | `/api/v1/appointments/{id}/cancel` | Cancel an appointment |
| PATCH | `/api/v1/appointments/{id}/confirm` | Confirm an appointment |
| PATCH | `/api/v1/appointments/{id}/complete` | Complete an appointment |

## 8. Core Data Models

The following models are planned.

### Doctor

- Id
- FullName
- Specialization
- LicenseNumber
- ConsultationFee
- IsActive

### Patient

- Id
- FullName
- Email
- PhoneNumber

### Appointment

- Id
- DoctorId
- PatientId
- StartTime
- EndTime
- Status

### AppointmentSlot

A slot represents a period of time that a doctor makes available for booking.

The appointment and slot models may be combined or separated depending on the final implementation design.

## 9. Appointment Statuses

The initial appointment lifecycle will support:

- Available
- Booked
- Confirmed
- Completed
- Cancelled

The implementation must enforce valid status transitions.

Cancelled appointments shall remain available for historical reference.

## 10. Business Rules and Data Integrity

- An appointment lasts 30 minutes.
- Clinic operating days are Monday through Saturday.
- Operating hours are 08:30 to 17:00 East Africa Time.
- A slot can only be booked once.
- Patients can only manage their own bookings.
- Doctors can only manage their own slots and appointments.
- Patients may cancel up to two hours before an appointment.
- Consultation fees are expressed using decimal values.
- Invalid dates, times, and booking requests must be rejected.

### 10.1 Double Booking Protection

Checking availability in application code alone is not sufficient.

The final database-backed implementation must protect booking operations against simultaneous requests.

Database constraints, transactions, or concurrency controls will be used to ensure that one slot cannot be successfully booked by multiple patients.

## 11. HTTP Status Codes

| Status | Meaning | Example |
|---|---|---|
| 200 | OK | Successful retrieval |
| 201 | Created | Appointment successfully created |
| 204 | No Content | Successful cancellation |
| 400 | Bad Request | Invalid input |
| 401 | Unauthorized | Missing or invalid authentication |
| 403 | Forbidden | Insufficient permissions |
| 404 | Not Found | Doctor or appointment not found |
| 409 | Conflict | Appointment slot already booked |
| 422 | Unprocessable Entity | Valid request format but failed business rule |
| 500 | Internal Server Error | Unexpected server failure |

## 12. Security Design

Security features will be introduced progressively.

Planned protections include:

- Password hashing through ASP.NET Core Identity.
- JWT-based authentication.
- Role-based authorization.
- Ownership checks for patient and doctor resources.
- Input validation.
- Safe error responses.
- Protection of sensitive information in logs.

## 13. Testing Strategy

The API will be tested throughout development.

Testing tools will include:

- Swagger UI.
- HTTP request files.
- PowerShell HTTP requests.
- Automated tests when the test project is introduced.

Each feature should be built and tested before its changes are committed.

Initial Day 51 acceptance checks:

| Test | Expected Result |
|---|---|
| GET health | 200 OK |
| GET doctors | 200 OK |
| GET existing doctor | 200 OK |
| GET unknown doctor | 404 Not Found |
| GET doctors with invalid page size | 400 Bad Request |

## 14. Future Improvements

Potential enhancements include:

- Database persistence using Entity Framework Core.
- Automated appointment reminders.
- Doctor profile image uploads.
- Payment integration.
- AI-assisted appointment scheduling.
- Administrative reporting.

## 15. Design Document Status

This document describes the initial architecture and API direction for ClinicBook.

The design will evolve as implementation and testing reveal additional requirements.

The SRS remains the primary source for functional and non-functional requirements.

