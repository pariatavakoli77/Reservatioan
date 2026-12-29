
namespace DoctorManagement.Domain.ValueObjects;

public sealed record DoctorAddress
{
    public string Province { get; }
    public string LocalArea { get; }
    public string Street { get; }
    public string BuildingNumber { get; }
    public string PostalCode { get; }
    public string? PhoneNumber1 { get; }
    public string? PhoneNumber2 { get; }

    public DoctorAddress(
        string province,
        string localArea,
        string street,
        string buildingNumber,
        string postalCode,
        string? phoneNumber1 = null,
        string? phoneNumber2 = null)
    {
        Province = ValidateRequired(province, nameof(province));
        LocalArea = ValidateRequired(localArea, nameof(localArea));
        Street = ValidateRequired(street, nameof(street));
        BuildingNumber = ValidateRequired(buildingNumber, nameof(buildingNumber));
        PostalCode = ValidateRequired(postalCode, nameof(postalCode));

        PhoneNumber1 = NormalizeOptional(phoneNumber1);
        PhoneNumber2 = NormalizeOptional(phoneNumber2);
    }

    private static string ValidateRequired(
        string value,
        string parameterName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException(
                "This field is required.",
                parameterName);
        }

        return value.Trim();
    }

    private static string? NormalizeOptional(string? value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? null
            : value.Trim();
    }
}
