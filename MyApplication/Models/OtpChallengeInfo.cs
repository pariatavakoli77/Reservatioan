
namespace MyApplication.Models;

public record OtpChallengeInfo(
    Guid ChallengeId,
    int ExpiresInSeconds
);
