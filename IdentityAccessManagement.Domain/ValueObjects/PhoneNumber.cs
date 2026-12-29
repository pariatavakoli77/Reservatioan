
namespace IdentityAccessManagement.Domain.ValueObjects;

public sealed record PhoneNumber
{
    public string Value { get; }

    public PhoneNumber(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Phone number is required.");

        value = value.Trim();

        if (!System.Text.RegularExpressions.Regex.IsMatch(
                value,
                @"^\+?[1-9]\d{7,14}$"))
        {
            throw new ArgumentException("Phone number is invalid.");
        }

        Value = value;
    }

    public override string ToString() => Value;
}
