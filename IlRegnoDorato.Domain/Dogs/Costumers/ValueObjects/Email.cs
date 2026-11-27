
using System.Net.Mail;

namespace IlRegnoDorato.Domain.Customers.ValueObjects;

public sealed record Email
{
    public string Value { get; }

    public Email(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException(
                "L'indirizzo email è obbligatorio.",
                nameof(value));
        }

        value = value.Trim();

        if (value.Length > 254)
        {
            throw new ArgumentException(
                "L'indirizzo email è troppo lungo.",
                nameof(value));
        }

        if (!MailAddress.TryCreate(value, out var address) ||
            address.Address != value)
        {
            throw new ArgumentException(
                "L'indirizzo email non è valido.",
                nameof(value));
        }

        Value = value;
    }

    public override string ToString()
    {
        return Value;
    }
}
