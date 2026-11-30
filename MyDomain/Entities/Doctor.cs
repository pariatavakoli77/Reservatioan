
using MyDomain.Enums;
using ReservatioanWebApplication.MyDomain.Enums;

namespace ReservatioanWebApplication.MyDomain.Entities;

public class Doctor
{
    public int Id { get; private set; }
    public int UserId { get; private set; }
    public User User { get; private set; } = null!;
    public string FirstName { get; private set; } = null!;
    public string LastName { get; private set; } = null!;
    public DateOnly BirthDate { get; private set; }
    public string MedicalCode { get; private set; } = null!;
    public DoctorSpecialty Specialty { get; private set; }
    public DoctorLicense LastLicense { get; private set; }
    public List<DayOfWeek> WorkDays { get; private set; } = new();
    public DoctorSlotDurationMinutes SlotDuration { get; private set; }
    public decimal ConsultationFee { get; private set; }
    public int AddressId { get; private set; }
    public Address Address { get; private set; } = null!;
    public TimeOnly StartWorkTime { get; private set; }
    public TimeOnly EndWorkTime { get; private set; }
    public DoctorVerificationStatus VerificationStatus { get; set; }
}
