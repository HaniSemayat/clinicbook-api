using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace ClinicBook.Api.Hubs;

[Authorize(Roles = "Patient")]
public sealed class AppointmentHub : Hub
{
    public static string PatientGroupName(int patientId) =>
        $"patient:{patientId}";

    public override async Task OnConnectedAsync()
    {
        var userId = Context.User?.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? Context.User?.FindFirstValue("sub");

        if (!int.TryParse(userId, out var patientId) || patientId < 1)
        {
            Context.Abort();
            return;
        }

        await Groups.AddToGroupAsync(
            Context.ConnectionId,
            PatientGroupName(patientId));

        await base.OnConnectedAsync();
    }
}
