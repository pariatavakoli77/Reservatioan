
using AppointmentManagement.Domain.Exceptions;

namespace AppointmentManagement.Domain.Entities;

public class AppointmentFile
{
    public Guid Id { get; private set; }
    public Guid ReservationId { get; private set; }
    public string FileName { get; private set; } = null!;
    public string FilePath { get; private set; } = null!;
    public string FileType { get; private set; } = null!;
    private AppointmentFile()
    {
    }

    internal AppointmentFile(
        Guid reservationId,
        string fileName,
        string filePath,
        string fileType)
    {
        if (reservationId == Guid.Empty)
            throw new DomainException("Reservation ID is required.");

        if (string.IsNullOrWhiteSpace(fileName))
            throw new DomainException("File name is required.");

        if (string.IsNullOrWhiteSpace(filePath))
            throw new DomainException("File path is required.");

        if (string.IsNullOrWhiteSpace(fileType))
            throw new DomainException("File type is required.");

        Id = Guid.NewGuid();
        ReservationId = reservationId;
        FileName = fileName;
        FilePath = filePath;
        FileType = fileType;
    }
}
