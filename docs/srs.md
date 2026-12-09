# Software Requirements Specification (SRS)

## Project: ClinicBook
**Project Title:** ClinicBook – Clinic Appointment Booking and Management System Using ASP.NET Core Web API

**Version:** 1.0  
**Status:** Initial Draft  
**Technology:** C#, ASP.NET Core Web API, .NET 8  
**Database:** To be determined during implementation

---

## 1. Introduction

### 1.1 Purpose

ClinicBook is a backend clinic appointment booking and management system developed using ASP.NET Core Web API.

The purpose of the system is to simplify how patients find doctors, view available appointment times, book appointments, and manage their bookings.

It also provides doctors with tools to manage their availability and appointments, while administrators manage doctor profiles and oversee clinic operations.

This document describes the system's requirements, scope, users, business rules, and expected behavior.

### 1.2 Project Background

In many clinics, patients book appointments by calling the clinic or visiting it in person. These processes can cause unnecessary queues, scheduling conflicts, and difficulties managing appointments.

ClinicBook aims to provide a centralized backend system that allows applications to communicate with clinic services through a RESTful API.

The API acts as the backend foundation. A frontend application may be developed separately in the future.

### 1.3 Intended Audience

This document is intended for:

- The project developer.
- Software developers who may extend the system.
- Testers who verify system functionality.
- Academic evaluators and other stakeholders.

### 1.4 Definitions and Abbreviations

| Term | Description |
|---|---|
| API | Application Programming Interface |
| REST | Representational State Transfer |
| HTTP | Hypertext Transfer Protocol |
| JSON | JavaScript Object Notation |
| DTO | Data Transfer Object |
| JWT | JSON Web Token |
| SRS | Software Requirements Specification |
| Admin | System administrator |
| ETB | Ethiopian Birr |

---

## 2. Overall Description

### 2.1 Product Perspective

ClinicBook is a standalone backend API.

It receives HTTP requests from clients, processes business rules, manages clinic information, and returns appropriate HTTP responses, usually in JSON format.

The system will initially be tested using Swagger UI and other API testing tools.

### 2.2 Product Scope

The initial version will provide:

- User registration and authentication.
- Role-based access for Admin, Doctor, and Patient.
- Doctor profile management.
- Doctor availability and appointment slot management.
- Appointment booking and cancellation.
- Appointment status management.
- Input validation and consistent error responses.
- API documentation and logging.

The system will focus on appointment management rather than medical diagnosis or treatment.

### 2.3 User Classes

#### 2.3.1 Administrator

The administrator manages the clinic's doctor profiles and has access to administrative operations.

Responsibilities:

- Create doctor profiles.
- Update doctor information.
- View doctor information.
- Activate or deactivate doctor profiles.
- Access authorized administrative information.

#### 2.3.2 Doctor

Doctors manage their own availability and appointments.

Responsibilities:

- View their appointment schedule.
- Create available appointment slots.
- Update or remove eligible available slots.
- View appointments assigned to them.
- Confirm appointments.
- Mark appointments as completed.

#### 2.3.3 Patient

Patients use the system to find doctors and manage their appointments.

Responsibilities:

- Register and log in.
- View available doctors.
- View available appointment slots.
- Book an appointment.
- View their own appointments.
- Cancel eligible appointments.

---

## 3. Functional Requirements

### FR-01: User Registration

The system shall allow new patients to register by providing the required personal information and valid credentials.

### FR-02: User Authentication

The system shall allow registered users to log in using their credentials.

Successful authentication shall return an access token.

### FR-03: Role Management

The system shall support three roles:

- Admin
- Doctor
- Patient

Access to protected operations shall depend on the authenticated user's role and permissions.

### FR-04: Doctor Management

The system shall allow administrators to create, view, update, activate, and deactivate doctor profiles.

### FR-05: Doctor Discovery

The system shall allow authenticated patients to browse available doctors and view relevant information, including their specialization and consultation fee.

### FR-06: Appointment Slot Management

The system shall allow doctors to create and manage their own available appointment slots.

### FR-07: Available Slot Discovery

The system shall allow patients to view available appointment slots and filter them by doctor and date.

### FR-08: Appointment Booking

The system shall allow authenticated patients to book an available appointment slot.

The system shall prevent multiple patients from booking the same slot.

### FR-09: Appointment Cancellation

The system shall allow patients to cancel their own appointments, subject to the cancellation deadline.

### FR-10: Appointment Confirmation

The system shall allow the assigned doctor to confirm an appointment.

### FR-11: Appointment Completion

The system shall allow the assigned doctor to mark an appointment as completed.

### FR-12: Appointment History

The system shall retain appointment records and their statuses so that completed and cancelled appointments are not lost.

### FR-13: Validation

The system shall validate incoming data before processing requests.

Invalid input shall produce an appropriate error response.

### FR-14: Error Handling

The system shall return consistent and meaningful error responses for failed operations.

Unexpected server errors shall not expose sensitive implementation details.

### FR-15: API Documentation

The system shall provide interactive API documentation through Swagger/OpenAPI.

---

## 4. Non-Functional Requirements

### NFR-01: Security

The system shall protect sensitive operations using authentication and authorization.

Passwords shall never be stored as plain text.

### NFR-02: Reliability

The system shall prevent conflicting bookings and maintain consistent appointment information.

### NFR-03: Performance

The system should respond efficiently to ordinary API requests.

Large collections should support pagination.

### NFR-04: Maintainability

The application shall use a clear separation of responsibilities between controllers, services, models, and other components.

### NFR-05: Usability

API endpoints and responses shall use consistent naming conventions and meaningful HTTP status codes.

### NFR-06: Scalability

The architecture should allow future improvements, including database integration, notifications, and additional features.

### NFR-07: Privacy

The system shall avoid exposing private user information unnecessarily.

Logs shall not contain passwords, access tokens, or sensitive patient information.

---

## 5. Business Rules

The following rules define the initial clinic operating policies.

### BR-01: Appointment Duration

Each appointment shall last 30 minutes.

### BR-02: Operating Days

The clinic shall operate Monday through Saturday.

### BR-03: Operating Hours

The clinic shall operate between 08:30 and 17:00 East Africa Time (EAT).

### BR-04: Consultation Fees

Initial consultation fees shall be:

| Specialization | Fee (ETB) |
|---|---:|
| General | 300 |
| Pediatrics | 400 |
| Gynecology | 500 |
| Dermatology | 450 |
| Cardiology | 600 |

### BR-05: Unique Booking

An appointment slot shall only be booked once.

### BR-06: Cancellation Deadline

Patients may cancel their appointments up to two hours before the scheduled start time.

### BR-07: Appointment Ownership

Patients may only view and cancel their own appointments.

Doctors may only manage their own appointment slots and assigned appointments.

### BR-08: Phone Number Format

The system shall accept valid Ethiopian phone number formats, including:

- 09XXXXXXXX
- 07XXXXXXXX
- +2519XXXXXXXX
- +2517XXXXXXXX

### BR-09: Appointment Records

Cancelled appointments shall remain in the system for historical reference.

### BR-10: Slot Availability

Only available slots may be booked.

---

## 6. External Interface Requirements

### 6.1 User Interface

The initial project shall not include a graphical frontend.

Users and developers shall interact with the API through Swagger UI or other HTTP clients.

### 6.2 Software Interfaces

The system shall expose RESTful HTTP endpoints.

Requests and responses shall primarily use JSON.

### 6.3 API Documentation Interface

Swagger/OpenAPI shall describe available endpoints, request parameters, response formats, and authorization requirements.

---

## 7. System Constraints and Assumptions

- The project shall initially be developed using .NET 8.
- The application shall use C# and ASP.NET Core Web API.
- The initial implementation shall focus on backend functionality.
- The system shall use East Africa Time (UTC+03:00) as its clinic operating time zone.
- Users shall have an internet connection to access the API.
- Authentication and authorization shall be implemented before protected production operations are exposed.
- No real patient information shall be used in development or testing.
- Database technology and deployment arrangements may be finalized during implementation.

---

## 8. Out of Scope

The following features are excluded from the initial implementation:

- Online payment processing.
- Video consultations.
- Medical records and prescriptions.
- Email and SMS reminders.
- Multiple clinic branches.
- A separate web or mobile frontend.
- AI-based appointment recommendations.

These features may be considered for future versions.

---

## 9. Expected Outcomes

At the completion of the initial project, ClinicBook should provide:

1. A functional ASP.NET Core Web API.
2. Patient registration and authentication.
3. Role-based access control.
4. Doctor profile management.
5. Appointment slot management.
6. Appointment booking and cancellation.
7. Protection against double booking.
8. Input validation and consistent error handling.
9. API documentation through Swagger.
10. A documented, maintainable GitHub project.

---

## 10. Future Enhancements

Potential future improvements include:

- Email and SMS appointment notifications.
- Online payment integration.
- Doctor profile image uploads.
- Appointment history and audit tracking.
- AI-assisted appointment scheduling.
- Clinic analytics and reporting.
- Multiple clinic branches.

---

## 11. Document Status

This SRS represents the initial requirements baseline for ClinicBook.

Requirements may be refined during development when technical limitations, testing results, or additional project needs justify a change.

Any significant change should be reflected in the documentation and corresponding implementation.
