# ClinicBook Security Notes

## Implemented protections

- JWT bearer authentication for protected endpoints.
- Password hashing using ASP.NET Core password hashing services.
- Public registration assigns the Patient role; users cannot select their own role.
- Patient ownership checks for appointment access and cancellation.
- Authentication rate limiting: five registration/login requests per minute per client IP, with no queue.
- Maximum Kestrel request body size: 1 MB.
- Security response headers:
  - X-Content-Type-Options: nosniff
  - X-Frame-Options: DENY
  - Referrer-Policy: no-referrer
  - Permissions-Policy: camera=(), microphone=(), geolocation=()
- Request ID tracking and privacy-conscious audit logging.
- HTTPS redirection.

## Secret configuration

Configure secrets through environment variables:

- `Jwt__SecretKey`: strong random secret of at least 32 bytes.
- `ClinicBook__AdminApiKey`: separate strong administrative key.

Never commit real secrets, access tokens, passwords, or API keys.

## Deployment considerations

- Replace development secrets before deployment.
- Configure `AllowedHosts` for the actual deployment domain.
- Use HTTPS in production.
- Configure trusted forwarded headers behind a reverse proxy. The current rate limiter uses the connection IP.
- Configure production logging and secret storage securely.
- The 1 MB limit is configured for Kestrel; other hosting servers or proxies may require their own request-size limits.

## Current limitations

- User and appointment data are stored in memory and are lost when the API restarts.
- Rate-limit counters are process-local.
- The admin endpoint uses API-key middleware rather than a complete Admin JWT workflow.
- Doctor account creation and doctor-to-user ownership mapping are not implemented.
- This project is an educational MVP, not a production-ready medical booking system.