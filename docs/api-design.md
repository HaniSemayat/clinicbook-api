# ClinicBook API Design

## 1. Overview

ClinicBook is a RESTful clinic backend built with C# and ASP.NET Core Web API on .NET 8.

The current implementation supports patient registration and login, doctor discovery, appointment booking and management, and secure image uploads.

**Current implementation note:** User and appointment data, doctor-photo metadata, and appointment-attachment metadata are stored in memory. Uploaded files are stored locally outside the web root. Data and upload metadata are not database-persistent.

## 2. Technology Stack

| Technology | Purpose |
|---|---|
| C# / .NET 8 | Application framework |
| ASP.NET Core Web API | HTTP API |
| JWT Bearer | Authentication |
| Swagger / OpenAPI | API documentation |
| Local file storage | Uploaded image files |
| Git and GitHub | Version control |

## 3. Architecture

The API uses controllers, services, DTOs, middleware, validation, and storage abstractions.

- **Controllers:** Handle HTTP requests and responses.
- **Services:** Implement business logic.
- **DTOs:** Define request and response contracts.
- **Middleware:** Handle cross-cutting concerns such as authentication support, admin API-key protection, request IDs, logging, and errors.
- **Storage:** `IFileStorage` abstracts file operations; `LocalFileStorage` stores files outside the web root.
- **In-memory stores:** Hold users, appointments, and upload metadata during application execution.

## 4. API Conventions

Base route: `/api/v1`

Responses use JSON unless an endpoint returns an image file.

Common HTTP methods:

| Method | Purpose |
|---|---|
| GET | Retrieve a resource |
| POST | Create or upload a resource |
| PATCH | Partially update a resource |
| DELETE | Delete or cancel a resource |

## 5. Implemented Endpoints

### 5.1 Authentication

| Method | Endpoint | Access | Purpose |
|---|---|---|---|
| POST | `/api/v1/auth/register` | Public | Register a patient |
| POST | `/api/v1/auth/login` | Public | Authenticate and obtain a JWT |
| GET | `/api/v1/auth/me` | Authenticated | Get the current user's identity |

Registration creates a Patient account. Clients cannot select an elevated role during registration.

### 5.2 Doctors

| Method | Endpoint | Access | Purpose |
|---|---|---|---|
| GET | `/api/v1/doctors` | Public | List active doctors |
| GET | `/api/v1/doctors/{id}` | Public | Get doctor details |
| GET | `/api/v1/doctors/{id}/slots` | Public | Get available appointment slots |
| GET | `/api/v1/doctors/{id}/photo` | Public | Retrieve the doctor's profile photo |

Doctor listing supports `page`, `pageSize`, and optional `specialization` query parameters.

### 5.3 Administration

| Method | Endpoint | Access | Purpose |
|---|---|---|---|
| GET | `/api/v1/admin/status` | Admin API key | Verify administrative access |
| POST | `/api/v1/admin/doctors/{id}/photo` | Admin API key | Upload or replace a doctor's public profile photo |

Administrative requests require the `X-Admin-Key` header. The key is configured on the server and must not be committed to source control.

### 5.4 Appointments

| Method | Endpoint | Access | Purpose |
|---|---|---|---|
| POST | `/api/v1/appointments` | Patient | Book an available slot |
| GET | `/api/v1/appointments/{id}` | Patient, Doctor, Admin | Retrieve an appointment |
| GET | `/api/v1/appointments/patient/{patientId}` | Patient owner | List the current patient's appointments |
| PATCH | `/api/v1/appointments/{id}/status` | Doctor, Admin | Update appointment status |
| DELETE | `/api/v1/appointments/{id}` | Patient owner, Admin | Cancel an appointment |
| POST | `/api/v1/appointments/{id}/attachment` | Patient owner | Upload or replace a private image attachment |
| GET | `/api/v1/appointments/{id}/attachment` | Patient owner, Doctor, Admin | Retrieve a private image attachment |

The booking endpoint takes `doctorId`, `patientId`, and `slotId`. The server replaces the supplied patient ID with the authenticated user's ID.

Patient ownership is checked before accessing or modifying patient-specific appointments and attachments.

### 5.5 Future Endpoints

Doctor account management, doctor-owned slot management, payment processing, and other features not listed under implemented endpoints remain future work.

## 6. Upload Design

Two image upload use cases are implemented:

1. **Doctor profile photos:** Uploaded by an administrator and publicly retrievable.
2. **Appointment attachments:** Uploaded by the patient who owns the appointment and retrieved through an authenticated endpoint.

Both use multipart form data with the form field named `file`.

### 6.1 File restrictions

| Rule | Implementation |
|---|---|
| Maximum file size | 5 MB |
| JPEG | `.jpg`, `.jpeg` |
| PNG | `.png` |
| WebP | `.webp` |
| MIME validation | Declared content type must match the extension |
| Signature validation | File bytes must match the accepted image signature |
| Stored filename | Server-generated GUID |
| Original filename | Retained as display metadata |
| Storage location | Local application data, outside web root |

The API rejects unsupported extensions, mismatched content types, oversized files, empty files, and invalid image signatures.

The request body limit allows 64 KB of multipart overhead in addition to the 5 MB file limit. Non-upload requests have a smaller request-body limit.

### 6.2 Upload error codes

| Error code | HTTP status | Meaning |
|---|---:|---|
| `FILE_REQUIRED` | 400 | No file was provided |
| `FILE_EMPTY` | 400 | Uploaded file is empty |
| `FILE_TYPE_NOT_ALLOWED` | 400 | Extension is not accepted |
| `FILE_CONTENT_TYPE_MISMATCH` | 400 | Declared MIME type does not match extension |
| `FILE_SIGNATURE_INVALID` | 400 | File bytes do not match the claimed image format |
| `FILE_TOO_LARGE` | 413 | File exceeds 5 MB |
| `DOCTOR_NOT_FOUND` | 404 | Doctor does not exist |
| `DOCTOR_PHOTO_NOT_FOUND` | 404 | Doctor photo is unavailable |
| `APPOINTMENT_NOT_FOUND` | 404 | Appointment does not exist |
| `ATTACHMENT_NOT_FOUND` | 404 | Appointment attachment is unavailable |

Admin authentication errors:

| Error code | HTTP status | Meaning |
|---|---:|---|
| `INVALID_ADMIN_KEY` | 401 | Missing or invalid admin API key |
| `ADMIN_KEY_NOT_CONFIGURED` | 500 | Server admin key is not configured |

### 6.3 File retrieval and caching

Doctor photos are public and use a one-week cache policy.

Appointment attachments use `Cache-Control: private, no-store`.

Replacing a photo or attachment updates its metadata and removes the previous stored file when possible.

### 6.4 Upload security limitations

The implementation validates extensions, declared MIME types, and file signatures. These checks do not replace malware scanning, image decoding/re-encoding, or a dedicated content inspection service.

Local file storage is not shared across multiple application instances. Upload metadata is in memory and is lost when the application restarts.

## 7. Business Rules

- Appointments last 30 minutes.
- Clinic operating days are Monday through Saturday.
- Operating hours are 08:30–17:00 East Africa Time.
- A slot can only be booked once within the running application instance.
- Patients can only manage their own appointments.
- Patients may cancel at least two hours before an appointment.
- Consultation fees are represented as decimal values.
- Invalid dates, times, and booking requests are rejected.

The current in-memory booking protection does not provide cross-instance or database-level concurrency guarantees.

## 8. Security

Implemented protections include:

- JWT authentication.
- Role-based authorization.
- Patient ownership checks.
- Admin API-key middleware.
- Password hashing.
- Request validation and body-size limits.
- Upload extension, MIME, and signature validation.
- Server-generated storage filenames.
- Storage outside the public web root.
- Private attachment cache controls.
- Structured error responses and request tracing.
- Security headers, rate limiting, and request logging.

## 9. HTTP Status Codes

| Status | Meaning |
|---|---|
| 200 | Successful retrieval or upload |
| 201 | Resource created |
| 204 | Successful update or cancellation with no response body |
| 400 | Invalid request |
| 401 | Authentication required or invalid credentials |
| 403 | Authenticated user lacks permission |
| 404 | Resource not found |
| 409 | Booking or business-rule conflict |
| 413 | Request or uploaded file too large |
| 500 | Unexpected server or configuration error |

## 10. Testing Strategy

The API is tested using:

- Swagger UI.
- `ClinicBook.Api.http`.
- PowerShell HTTP requests.
- The ClinicBook Postman collection.
- Automated tests as a future enhancement.

Upload tests cover valid images, oversized files, unsupported extensions, and content whose bytes do not match its image extension.

## 11. Future Improvements

- Database persistence using Entity Framework Core.
- Persistent upload metadata.
- Cloud/object storage.
- Malware scanning and image re-encoding.
- Doctor account management and doctor-to-appointment assignment.
- Automated appointment reminders.
- Payment integration.
- Automated integration tests.

## 12. Design Document Status

This document describes the current implementation and distinguishes it from planned functionality.

The SRS remains the primary source for functional and non-functional requirements.

## 13. Appointment Notifications

The appointment service triggers notification events after successful operations.

| Event | Trigger |
|---|---|
| `AppointmentBooked` | A patient successfully books an appointment |
| `AppointmentCancelled` | An appointment is successfully cancelled |
| `AppointmentStatusChanged` | An appointment status is successfully changed |

### Current delivery implementation

- `IAppointmentNotificationService` separates notification operations from appointment business logic.
- `INotificationSender` abstracts the delivery mechanism.
- `LoggingNotificationSender` simulates email delivery by writing notification details to application logs.
- Notification templates HTML-encode patient, doctor, and status values.
- Appointment display times are formatted with the East Africa Time offset.
- Notification errors are logged and do not undo successful appointment operations.
- SMS delivery is not implemented. The application currently has no patient phone-number field or SMS provider, so SMS is explicitly logged as skipped.

### Delivery limitations

This is a local synchronous notification simulation, not a real email or SMS delivery system.

Notifications are not stored in a durable queue. A process failure can lose an event, and there are no delivery retries or provider acknowledgements.

Future improvements include a background worker, durable outbox/queue, retry policies, real email provider integration, verified patient phone numbers, and an SMS gateway.
