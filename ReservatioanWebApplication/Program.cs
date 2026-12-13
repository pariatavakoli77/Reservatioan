using AppointmentManagement.Infrastructure.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using MyApplication ;
using MyInfrastructure;
using Reservatioan.MySharedPresentation.PresentationLayerExtentions;
using DoctorManagement.Infrastructure.DependencyInjection;

using IdentityAccessManagement.Infrastructure;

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
builder.Services.AddDoctorManagementInfrastructure(
    builder.Configuration.GetConnectionString("DefaultConnection")!
);

//builder.Services.AddCors();
builder.Services.AddCorsPolicy(MyAllowSpecificOrigins);

builder.Services.AddIdentityAccessInfrastructure(
    builder.Configuration.GetConnectionString("DefaultConnection")!);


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
