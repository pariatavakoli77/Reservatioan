
namespace AppointmentManagement.Application.Common.Exceptions;

public sealed class AppointmentConcurrencyException : Exception
{
    public AppointmentConcurrencyException()
        : base("The appointment was modified by another request.")
    {
    }
}
