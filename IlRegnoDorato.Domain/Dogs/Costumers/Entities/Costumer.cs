
using IlRegnoDorato.Domain.Customers.Enums;
using IlRegnoDorato.Domain.Customers.ValueObjects;

namespace IlRegnoDorato.Domain.Customers.Entities;

public class Customer
{
    // ==========================================
    // IDENTIFICATION
    // ==========================================

    public Guid Id { get; private set; }

    public string FirstName { get; private set; }

    public string LastName { get; private set; }

    public DateOnly? BirthDate { get; private set; }

    public string? FiscalCode { get; private set; }


    // ==========================================
    // CONTACT INFORMATION
    // ==========================================

    public Email? Email { get; private set; }

    public PhoneNumber? PhoneNumber { get; private set; }


    // ==========================================
    // ADDRESSES
    // ==========================================

    public Address? ResidenceAddress { get; private set; }

    public Address? BillingAddress { get; private set; }

    public Address? ShippingAddress { get; private set; }


    // ==========================================
    // STATUS AND NOTES
    // ==========================================

    public CustomerStatus Status { get; private set; }

    public string? Notes { get; private set; }


    // ==========================================
    // MARKETING
    // ==========================================

    public bool MarketingConsent { get; private set; }

    public DateTimeOffset? MarketingConsentUpdatedAt
    {
        get;
        private set;
    }


    // ==========================================
    // AUDIT
    // ==========================================

    public DateTimeOffset CreatedAt { get; private set; }

    public DateTimeOffset? UpdatedAt { get; private set; }


    // ==========================================
    // CONSTRUCTOR
    // ==========================================

    public Customer(string firstName, string lastName)
    {
        ValidateName(firstName, nameof(firstName));
        ValidateName(lastName, nameof(lastName));

        Id = Guid.NewGuid();

        FirstName = firstName.Trim();
        LastName = lastName.Trim();

        Status = CustomerStatus.Active;
        MarketingConsent = false;

        CreatedAt = DateTimeOffset.UtcNow;
    }


    // ==========================================
    // PERSONAL INFORMATION METHODS
    // ==========================================

    public void UpdateName(
        string firstName,
        string lastName)
    {
        EnsureNotArchived();

        ValidateName(firstName, nameof(firstName));
        ValidateName(lastName, nameof(lastName));

        FirstName = firstName.Trim();
        LastName = lastName.Trim();

        MarkAsUpdated();
    }


    public void UpdateBirthDate(DateOnly? birthDate)
    {
        EnsureNotArchived();

        if (birthDate.HasValue)
        {
            DateOnly today =
                DateOnly.FromDateTime(DateTime.Today);

            if (birthDate.Value == default ||
                birthDate.Value > today)
            {
                throw new ArgumentException(
                    "La data di nascita non è valida.",
                    nameof(birthDate));
            }
        }

        BirthDate = birthDate;

        MarkAsUpdated();
    }


    public void AssignFiscalCode(string fiscalCode)
    {
        EnsureNotArchived();

        if (string.IsNullOrWhiteSpace(fiscalCode))
        {
            throw new ArgumentException(
                "Il codice fiscale è obbligatorio.",
                nameof(fiscalCode));
        }

        fiscalCode = fiscalCode.Trim().ToUpperInvariant();

        if (fiscalCode.Length != 16 ||
            !fiscalCode.All(char.IsAsciiLetterOrDigit))
        {
            throw new ArgumentException(
                "Il codice fiscale deve contenere 16 caratteri alfanumerici.",
                nameof(fiscalCode));
        }

        FiscalCode = fiscalCode;

        MarkAsUpdated();
    }


    public void RemoveFiscalCode()
    {
        EnsureNotArchived();

        FiscalCode = null;

        MarkAsUpdated();
    }


    // ==========================================
    // CONTACT METHODS
    // ==========================================

    public void AssignEmail(string email)
    {
        EnsureNotArchived();

        Email = new Email(email);

        MarkAsUpdated();
    }


    public void RemoveEmail()
    {
        EnsureNotArchived();

        Email = null;

        MarkAsUpdated();
    }


    public void AssignPhoneNumber(string phoneNumber)
    {
        EnsureNotArchived();

        PhoneNumber = new PhoneNumber(phoneNumber);

        MarkAsUpdated();
    }


    public void RemovePhoneNumber()
    {
        EnsureNotArchived();

        PhoneNumber = null;

        MarkAsUpdated();
    }


    // ==========================================
    // ADDRESS METHODS
    // ==========================================

    public void UpdateResidenceAddress(Address address)
    {
        EnsureNotArchived();

        ArgumentNullException.ThrowIfNull(address);

        ResidenceAddress = address;

        MarkAsUpdated();
    }


    public void UpdateBillingAddress(Address address)
    {
        EnsureNotArchived();

        ArgumentNullException.ThrowIfNull(address);

        BillingAddress = address;

        MarkAsUpdated();
    }


    public void UpdateShippingAddress(Address address)
    {
        EnsureNotArchived();

        ArgumentNullException.ThrowIfNull(address);

        ShippingAddress = address;

        MarkAsUpdated();
    }


    public void RemoveResidenceAddress()
    {
        EnsureNotArchived();

        ResidenceAddress = null;

        MarkAsUpdated();
    }


    public void RemoveBillingAddress()
    {
        EnsureNotArchived();

        BillingAddress = null;

        MarkAsUpdated();
    }


    public void RemoveShippingAddress()
    {
        EnsureNotArchived();

        ShippingAddress = null;

        MarkAsUpdated();
    }


    public void UseResidenceAsBillingAddress()
    {
        EnsureNotArchived();

        if (ResidenceAddress is null)
        {
            throw new InvalidOperationException(
                "L'indirizzo di residenza non è presente.");
        }

        BillingAddress = ResidenceAddress;

        MarkAsUpdated();
    }


    public void UseResidenceAsShippingAddress()
    {
        EnsureNotArchived();

        if (ResidenceAddress is null)
        {
            throw new InvalidOperationException(
                "L'indirizzo di residenza non è presente.");
        }

        ShippingAddress = ResidenceAddress;

        MarkAsUpdated();
    }


    // ==========================================
    // MARKETING METHODS
    // ==========================================

    public void GrantMarketingConsent()
    {
        EnsureNotArchived();

        if (MarketingConsent)
            return;

        MarketingConsent = true;

        MarketingConsentUpdatedAt =
            DateTimeOffset.UtcNow;

        MarkAsUpdated();
    }


    public void RevokeMarketingConsent()
    {
        if (!MarketingConsent)
            return;

        MarketingConsent = false;

        MarketingConsentUpdatedAt =
            DateTimeOffset.UtcNow;

        MarkAsUpdated();
    }


    // ==========================================
    // STATUS METHODS
    // ==========================================

    public void Activate()
    {
        if (Status != CustomerStatus.Inactive)
        {
            throw new InvalidOperationException(
                "Il cliente non può essere attivato.");
        }

        Status = CustomerStatus.Active;

        MarkAsUpdated();
    }


    public void Deactivate()
    {
        if (Status != CustomerStatus.Active)
        {
            throw new InvalidOperationException(
                "Il cliente non risulta attivo.");
        }

        Status = CustomerStatus.Inactive;

        MarkAsUpdated();
    }


    public void Archive()
    {
        EnsureNotArchived();

        Status = CustomerStatus.Archived;

        RevokeMarketingConsent();

        MarkAsUpdated();
    }


    // ==========================================
    // NOTES
    // ==========================================

    public void UpdateNotes(string? notes)
    {
        EnsureNotArchived();

        Notes = string.IsNullOrWhiteSpace(notes)
            ? null
            : notes.Trim();

        MarkAsUpdated();
    }


    // ==========================================
    // CALCULATED VALUES
    // ==========================================

    public string GetFullName()
    {
        return $"{FirstName} {LastName}";
    }


    public int? GetAge()
    {
        if (!BirthDate.HasValue)
            return null;

        DateOnly today =
            DateOnly.FromDateTime(DateTime.Today);

        DateOnly birthDate = BirthDate.Value;

        int age = today.Year - birthDate.Year;

        if (birthDate.AddYears(age) > today)
        {
            age--;
        }

        return age;
    }


    public bool HasContactInformation()
    {
        return Email is not null ||
               PhoneNumber is not null;
    }


    // ==========================================
    // PRIVATE VALIDATION METHODS
    // ==========================================

    private static void ValidateName(
        string name,
        string parameterName)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException(
                "Il nome o cognome è obbligatorio.",
                parameterName);
        }

        if (name.Trim().Length > 100)
        {
            throw new ArgumentException(
                "Il campo non può superare 100 caratteri.",
                parameterName);
        }
    }


    private void EnsureNotArchived()
    {
        if (Status == CustomerStatus.Archived)
        {
            throw new InvalidOperationException(
                "Il cliente risulta archiviato.");
        }
    }


    private void MarkAsUpdated()
    {
        UpdatedAt = DateTimeOffset.UtcNow;
    }
}
