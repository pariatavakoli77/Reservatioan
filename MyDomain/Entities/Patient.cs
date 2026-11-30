
using ReservatioanWebApplication.MyDomain.Enums;
using System.Reflection;

namespace ReservatioanWebApplication.MyDomain.Entities;

public class Patient
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public DateTime BirthDate { get; set; }
    public Gender Gender { get; set; }
}
