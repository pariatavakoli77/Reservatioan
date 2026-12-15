
using DoctorManagement.Application;
using DoctorManagement.Infrastructure.DependencyInjection;
using IdentityAccessManagement.Infrastructure;
using Reservatioan.MySharedPresentation.PresentationLayerExtentions;
using AppointmentManagement.Application.DependencyInjection;
using AppointmentManagement.Infrastructure.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

var corsPolicyName = "_myAllowSpecificOrigins";

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var connectionString =
    builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "Connection string not found");

builder.Services
    .AddApplication()
    .AddVersioning();

builder.Services.AddAppointmentManagementApplication();

builder.Services.AddAppointmentManagementInfrastructure(
    builder.Configuration);

builder.Services.AddDoctorManagementInfrastructure(
    connectionString);

builder.Services.AddIdentityAccessInfrastructure(
    connectionString);

builder.Services.AddCorsPolicy(corsPolicyName);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors(corsPolicyName);

app.UseAuthentication();
app.UseAuthorization();

app.MapHealthChecks("/healthz");
app.MapControllers();

app.Run();
