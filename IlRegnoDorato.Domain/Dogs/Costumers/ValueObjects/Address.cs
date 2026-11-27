
namespace IlRegnoDorato.Domain.Customers.ValueObjects;

public sealed record Address
{
    public string Street { get; }

    public string HouseNumber { get; }

    public string PostalCode { get; }

    public string City { get; }

    public string? Province { get; }

    public string Country { get; }

    public Address(
        string street,
        string houseNumber,
        string postalCode,
        string city,
        string? province,
        string country = "IT")
    {
        Street = ValidateRequired(street, nameof(street));

        HouseNumber = ValidateRequired(
            houseNumber, nameof(houseNumber));

        PostalCode = ValidateRequired(
            postalCode, nameof(postalCode));

        City = ValidateRequired(city, nameof(city));

        Province = string.IsNullOrWhiteSpace(province)
            ? null
            : province.Trim();

        Country = ValidateRequired(country, nameof(country))
            .ToUpperInvariant();

        if (Country.Length != 2 ||
            !Country.All(char.IsAsciiLetter))
        {
            throw new ArgumentException(
                "Il Paese deve essere indicato con un codice di due lettere.",
                nameof(country));
        }

        if (Country == "IT" &&
            (PostalCode.Length != 5 ||
             !PostalCode.All(char.IsAsciiDigit)))
        {
            throw new ArgumentException(
                "Il CAP italiano deve contenere 5 cifre.",
                nameof(postalCode));
        }
    }

    private static string ValidateRequired(
        string value,
        string parameterName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException(
                "Il campo è obbligatorio.",
                parameterName);
        }

        return value.Trim();
    }

    public override string ToString()
    {
        string province = Province is null
            ? string.Empty
            : $" ({Province})";

        return $"{Street} {HouseNumber}, " +
               $"{PostalCode} {City}{province}, {Country}";
    }
}
