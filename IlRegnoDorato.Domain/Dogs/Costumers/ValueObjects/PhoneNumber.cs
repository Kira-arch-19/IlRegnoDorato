
using System.Linq;

namespace IlRegnoDorato.Domain.Customers.ValueObjects;

public sealed record PhoneNumber
{
    public string Value { get; }

    public PhoneNumber(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException(
                "Il numero di telefono è obbligatorio.",
                nameof(value));
        }

        value = Normalize(value);

        string digits = value.StartsWith("+")
            ? value[1..]
            : value;

        if (digits.Length < 6 ||
            digits.Length > 15 ||
            !digits.All(char.IsAsciiDigit))
        {
            throw new ArgumentException(
                "Il numero di telefono non è valido.",
                nameof(value));
        }

        Value = value;
    }

    private static string Normalize(string value)
    {
        value = value.Trim()
            .Replace(" ", "")
            .Replace("-", "")
            .Replace("(", "")
            .Replace(")", "")
            .Replace(".", "");

        if (value.StartsWith("00"))
        {
            value = "+" + value[2..];
        }

        return value;
    }

    public override string ToString()
    {
        return Value;
    }
}
