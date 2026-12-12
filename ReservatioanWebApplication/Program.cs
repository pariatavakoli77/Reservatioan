using AppointmentManagement.Infrastructure.DependencyInjection;
using AppointmentManagement.Infrastructure.Persistence;
using Asp.Versioning;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using MyApplication ;
using MyInfrastructure;
using Reservatioan.MySharedPresentation.PresentationLayerExtentions;
using ReservatioanWebApplication.Data;
using ReservatioanWebApplication.MyApplication.Interfaces;
using ReservatioanWebApplication.MyInfrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var MyAllowSpecificOrigins = "_myAllowSpecificOrigins";

builder.Services.AddControllers();
string connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ??
            throw new InvalidOperationException("Connection string not found");
builder.Services
    .AddApplication()
    .AddVersioning()
    .AddInfrastructure(connectionString)
    .AddCors();


builder.Services.AddAppointmentInfrastructure(
    builder.Configuration);

//builder.Services.AddCors();
builder.Services.AddCorsPolicy(MyAllowSpecificOrigins);


// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapHealthChecks("/healthz");
app.UseHttpsRedirection();
app.UseCors(MyAllowSpecificOrigins);
app.UseAuthorization();
app.MapControllers();
app.Run();
