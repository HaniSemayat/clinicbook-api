using ClinicBook.Api.Configuration;
using ClinicBook.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Register application services.
builder.Services.AddSingleton<IDoctorService, DoctorService>();

// Load clinic settings from appsettings.json.
builder.Services.Configure<ClinicSettings>(
    builder.Configuration.GetSection("ClinicSettings"));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
