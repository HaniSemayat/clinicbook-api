using System.Text.Json.Serialization;
using ClinicBook.Api.Configuration;
using ClinicBook.Api.Data;
using ClinicBook.Api.DTOs.Common;
using ClinicBook.Api.Middleware;
using ClinicBook.Api.Services;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddControllers()
    .ConfigureApiBehaviorOptions(options =>
    {
        options.InvalidModelStateResponseFactory = context =>
        {
            var message = context.ModelState.Values
                .SelectMany(value => value.Errors)
                .Select(error => error.ErrorMessage)
                .FirstOrDefault();

            return new BadRequestObjectResult(
                ApiErrorResponse.Create(
                    "VALIDATION_ERROR",
                    message ?? "The request is invalid."));
        };
    })
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.UnmappedMemberHandling =
            JsonUnmappedMemberHandling.Disallow;
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<InMemoryAppointmentStore>();

builder.Services.AddSingleton<IDoctorService, DoctorService>();
builder.Services.AddSingleton<IAppointmentSlotService, AppointmentSlotService>();
builder.Services.AddSingleton<IAppointmentService, AppointmentService>();

builder.Services.Configure<ClinicSettings>(
    builder.Configuration.GetSection("ClinicSettings"));

builder.Services.AddCors(options =>
{
    options.AddPolicy("FrontendPolicy", policy =>
    {
        policy
            .WithOrigins(
                "http://localhost:3000",
                "http://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseMiddleware<RequestIdMiddleware>();
app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseMiddleware<SlowRequestMiddleware>();
app.UseMiddleware<AuditLogMiddleware>();
app.UseMiddleware<AdminApiKeyMiddleware>();

app.UseHttpsRedirection();
app.UseCors("FrontendPolicy");
app.UseAuthorization();
app.MapControllers();

app.Run();






