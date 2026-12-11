# ClinicBook API — Logging Policy

## 1. Purpose

ClinicBook uses application logs to monitor API health, investigate errors,
identify slow requests, and support security auditing.

## 2. Information We May Log

The API may record:

- HTTP request method.
- Route template (not personal data in the actual URL).
- HTTP response status code.
- Request processing duration.
- Unique request ID.
- Exception type for unexpected errors.
- Slow request warnings.

## 3. Information We Must Never Log

The API must not log:

- Patient names.
- Patient phone numbers.
- Passwords or password hashes.
- JWT access or refresh tokens.
- Admin API keys.
- Authorization headers.
- Request or response bodies containing personal information.
- Medical records or other confidential patient information.

Query strings must not be logged because they may contain sensitive values.

## 4. Logging Levels

| Level | Purpose |
|---|---|
| Information | Normal API audit events |
| Warning | Slow requests and unusual conditions |
| Error | Unexpected application failures |
| Critical | Essential security configuration failures |

## 5. Request Tracking

Every request receives a unique request ID.

The ID is returned through the X-Request-ID response header
and included in relevant application logs.

It helps developers correlate requests and investigate failures.

## 6. Performance Monitoring

Requests taking at least 1000 milliseconds generate a warning.

The warning records request metadata and duration without recording
patient information.

## 7. Security and Access

- Logs must only be accessible to authorized personnel.
- Secrets and credentials must never be committed to Git.
- Production logs should be stored securely.
- Log retention must follow the organization's applicable policies.

## 8. Error Handling

Unexpected errors are logged with their exception type and request ID.

Internal exception details, stack traces, and sensitive information
must not be exposed in API error responses.

## 9. Review

This policy should be reviewed whenever logging behavior,
security requirements, or data handling practices change.
