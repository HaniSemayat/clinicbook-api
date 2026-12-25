# ClinicBook Real-Time Appointment Notifications

## 1. Overview

ClinicBook uses ASP.NET Core SignalR to deliver real-time appointment notifications to authenticated patients.

This feature complements the existing email notification service. It allows connected patient applications to receive appointment updates without repeatedly polling the REST API.

The implementation currently supports three events:

- `AppointmentBooked`
- `AppointmentCancelled`
- `AppointmentStatusChanged`

## 2. Technology

- ASP.NET Core SignalR
- JWT Bearer authentication
- ASP.NET Core authorization
- Patient-specific SignalR groups
- Dependency injection through `IHubContext`

SignalR is available through the ASP.NET Core shared framework. No additional NuGet package was required.

## 3. Connection Endpoint

The SignalR hub is available at:

`/hubs/appointments`

Local development URL:

`http://localhost:5137/hubs/appointments`

The endpoint supports SignalR negotiation and WebSocket connections.

## 4. Authentication and Authorization

The hub requires a valid JWT access token.

Only authenticated users with the `Patient` role can connect.

For WebSocket and Server-Sent Events transports, the client supplies the token through the `access_token` query parameter.

Example:

`/hubs/appointments?access_token=YOUR_ACCESS_TOKEN`

The API reads this query parameter only for requests under `/hubs/appointments`.

The hub obtains the authenticated patient ID from validated JWT claims and automatically adds the connection to the corresponding patient group.

Clients cannot select another patient's group by supplying a patient ID.

### Security considerations

- Anonymous connections are rejected.
- Users without the Patient role cannot connect.
- Patient group membership is determined server-side.
- Real-time event payloads exclude patient email addresses and unnecessary personal information.
- Production deployments must use HTTPS and secure WebSocket connections (`wss://`).

## 5. Patient Groups

Each patient receives a private SignalR group.

The group naming convention is:

`patient:{patientId}`

For example:

`patient:12`

When a patient connects, the hub reads the authenticated user ID and joins that patient's group.

Appointment events are sent only to the group associated with the appointment's patient ID.

## 6. Supported Events

### 6.1 AppointmentBooked

Triggered after a new appointment has been successfully created.

Event name: `AppointmentBooked`

### 6.2 AppointmentCancelled

Triggered after an appointment has been successfully cancelled.

Event name: `AppointmentCancelled`

### 6.3 AppointmentStatusChanged

Triggered after an authorized appointment status update.

Event name: `AppointmentStatusChanged`

## 7. Event Payload

All three events use the same DTO:

`AppointmentRealtimeEventDto`

Example:

```json
{
  "appointmentId": 2,
  "doctorId": 1,
  "startTime": "2026-12-26T09:00:00+03:00",
  "endTime": "2026-12-26T09:30:00+03:00",
  "status": "Completed",
  "occurredAtUtc": "2026-12-25T21:27:23.2117858+00:00"
}
```

| Property | Description |
|---|---|
| `appointmentId` | Unique appointment identifier |
| `doctorId` | Associated doctor identifier |
| `startTime` | Appointment start time, including UTC offset |
| `endTime` | Appointment end time, including UTC offset |
| `status` | Current appointment status |
| `occurredAtUtc` | UTC timestamp when the notification was generated |

The payload intentionally excludes patient credentials and email addresses.

## 8. Notification Flow

1. A patient creates or cancels an appointment, or an authorized user updates its status.
2. The appointment controller invokes the appointment service.
3. The appointment service completes the relevant operation.
4. The notification service handles the existing email notification behavior.
5. The notification service creates an `AppointmentRealtimeEventDto`.
6. SignalR sends the event to the patient's group.
7. Connected clients receive the corresponding event.

SignalR delivery is best-effort. A real-time delivery failure is logged and does not reverse a successful appointment operation.

## 9. Client Integration

A JavaScript or React client can connect using the Microsoft SignalR client library.

Install:

```bash
npm install @microsoft/signalr
```

Example:

```javascript
import * as signalR from "@microsoft/signalr";

const connection = new signalR.HubConnectionBuilder()
  .withUrl("https://your-api-domain.com/hubs/appointments", {
    accessTokenFactory: () => accessToken
  })
  .withAutomaticReconnect()
  .build();

connection.on("AppointmentBooked", (appointment) => {
  console.log("Appointment booked:", appointment);
});

connection.on("AppointmentCancelled", (appointment) => {
  console.log("Appointment cancelled:", appointment);
});

connection.on("AppointmentStatusChanged", (appointment) => {
  console.log("Appointment status changed:", appointment);
});

await connection.start();
```

The `accessTokenFactory` supplies the patient's JWT to the SignalR client.

The client should handle access tokens securely and must not log or expose them.

## 10. Configuration

SignalR is registered in `Program.cs`:

```csharp
builder.Services.AddSignalR();
```

The hub endpoint is mapped using:

```csharp
app.MapHub<AppointmentHub>("/hubs/appointments");
```

The JWT authentication configuration reads `access_token` for the appointment hub endpoint so WebSocket authentication works correctly.

## 11. Testing and Verification

The implementation was tested against a running local API.

| Test | Expected result | Result |
|---|---|---|
| Anonymous hub negotiation | HTTP 401 | Passed |
| Authenticated Patient negotiation | Successful negotiation | Passed |
| Patient WebSocket connection | Connection established | Passed |
| SignalR JSON handshake | Successful handshake | Passed |
| Appointment booking | `AppointmentBooked` received | Passed |
| Appointment cancellation | `AppointmentCancelled` received | Passed |
| Appointment status update | `AppointmentStatusChanged` received | Passed |
| Patient attempts status update | HTTP 403 | Passed |
| Doctor test identity updates status | HTTP 204 | Passed |

The status-change test used a temporary synthetic Doctor-role JWT generated with the application's existing `JwtTokenService`. No test-only endpoint or permanent Doctor account was added.

The API solution build also completed successfully with zero warnings and zero errors after the implementation.

## 12. Current Limitations

- Only connected clients receive events immediately.
- There is no durable event queue or notification history.
- Disconnected clients do not automatically receive missed events.
- Background delivery and retry mechanisms are not implemented.
- Appointment data is currently stored in memory.
- Multi-instance SignalR deployment and a shared backplane are not configured.
- Doctor account provisioning and Doctor-to-user mapping are not implemented.

For production use, consider persistent storage, durable notifications, retry handling, secure HTTPS deployment, and a suitable SignalR scale-out strategy.

## 13. Related Source Files

| File | Responsibility |
|---|---|
| `Hubs/AppointmentHub.cs` | Authenticated SignalR hub and patient group membership |
| `DTOs/Appointments/AppointmentRealtimeEventDto.cs` | Real-time event payload |
| `Services/IAppointmentNotificationService.cs` | Notification service contract |
| `Services/AppointmentNotificationService.cs` | Email and SignalR notification delivery |
| `Services/IAppointmentService.cs` | Appointment service contract |
| `Services/AppointmentService.cs` | Appointment business operations |
| `Controllers/AppointmentsController.cs` | Appointment HTTP endpoints |
| `Program.cs` | SignalR registration, endpoint mapping, and JWT configuration |

---

**Project:** ClinicBook  
**Framework:** ASP.NET Core 8  
**Feature:** Real-Time Appointment Notifications  
**Transport:** SignalR / WebSockets