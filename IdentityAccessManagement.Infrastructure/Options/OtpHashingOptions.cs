
namespace IdentityAccessManagement.Infrastructure.Options;

public sealed class OtpHashingOptions
{
    public string SecretKey { get; set; } = string.Empty;
}
