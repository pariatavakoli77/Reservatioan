using IdentityAccessManagement.Domain.Enums;
using Microsoft.AspNetCore.Identity;

namespace IdentityAccessManagement.Infrastructure.Identity;

public class ApplicationUser : IdentityUser<Guid>
{
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public string NationalCode { get; set; } = null!;
    public DateOnly? BirthDate { get; set; }
    public UserAccountStatus AccountStatus { get; set; }
        = UserAccountStatus.Active;
}