
using IlRegnoDorato.Domain.Customers.Entities;
using IlRegnoDorato.Domain.Customers.Enums;
using IlRegnoDorato.Domain.Customers.ValueObjects;

namespace IlRegnoDorato.Tests.Tests.Customers;

public class CustomerTests
{
    private static Customer CreateCustomer()
    {
        return new Customer("Mario", "Rossi");
    }

    private static Address CreateAddress()
    {
        return new Address(
            "Via Roma",
            "10",
            "21100",
            "Varese",
            "VA");
    }


    // ==========================================
    // CONSTRUCTOR TESTS
    // ==========================================

    [Fact]
    public void Constructor_ShouldCreateValidCustomer()
    {
        var customer = CreateCustomer();

        Assert.NotEqual(Guid.Empty, customer.Id);
        Assert.Equal("Mario", customer.FirstName);
        Assert.Equal("Rossi", customer.LastName);
        Assert.Equal(CustomerStatus.Active, customer.Status);
        Assert.False(customer.MarketingConsent);
        Assert.Null(customer.UpdatedAt);
        Assert.NotEqual(default, customer.CreatedAt);
    }

    [Fact]
    public void Constructor_ShouldGenerateUniqueIds()
    {
        var first = CreateCustomer();
        var second = CreateCustomer();

        Assert.NotEqual(first.Id, second.Id);
    }

    [Fact]
    public void Constructor_ShouldTrimNames()
    {
        var customer = new Customer(" Mario ", " Rossi ");

        Assert.Equal("Mario", customer.FirstName);
        Assert.Equal("Rossi", customer.LastName);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_ShouldRejectInvalidFirstName(string? name)
    {
        Assert.Throws<ArgumentException>(
            () => new Customer(name!, "Rossi"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_ShouldRejectInvalidLastName(string? name)
    {
        Assert.Throws<ArgumentException>(
            () => new Customer("Mario", name!));
    }

    [Fact]
    public void Constructor_ShouldRejectTooLongName()
    {
        Assert.Throws<ArgumentException>(
            () => new Customer(new string('a', 101), "Rossi"));
    }

    [Fact]
    public void Constructor_ShouldInitializeOptionalValuesAsNull()
    {
        var customer = CreateCustomer();

        Assert.Null(customer.BirthDate);
        Assert.Null(customer.FiscalCode);
        Assert.Null(customer.Email);
        Assert.Null(customer.PhoneNumber);
        Assert.Null(customer.ResidenceAddress);
        Assert.Null(customer.BillingAddress);
        Assert.Null(customer.ShippingAddress);
        Assert.Null(customer.Notes);
        Assert.Null(customer.MarketingConsentUpdatedAt);
    }


    // ==========================================
    // PERSONAL INFORMATION TESTS
    // ==========================================

    [Fact]
    public void UpdateName_ShouldChangeCustomerName()
    {
        var customer = CreateCustomer();

        customer.UpdateName("Luigi", "Verdi");

        Assert.Equal("Luigi", customer.FirstName);
        Assert.Equal("Verdi", customer.LastName);
        Assert.NotNull(customer.UpdatedAt);
    }

    [Fact]
    public void UpdateName_ShouldRejectInvalidName()
    {
        var customer = CreateCustomer();

        Assert.Throws<ArgumentException>(
            () => customer.UpdateName("", "Verdi"));

        Assert.Equal("Mario", customer.FirstName);
        Assert.Equal("Rossi", customer.LastName);
    }

    [Fact]
    public void UpdateBirthDate_ShouldAssignValidDate()
    {
        var customer = CreateCustomer();
        var birthDate = new DateOnly(1990, 5, 15);

        customer.UpdateBirthDate(birthDate);

        Assert.Equal(birthDate, customer.BirthDate);
    }

    [Fact]
    public void UpdateBirthDate_ShouldRejectFutureDate()
    {
        var customer = CreateCustomer();

        var futureDate =
            DateOnly.FromDateTime(DateTime.Today).AddDays(1);

        Assert.Throws<ArgumentException>(
            () => customer.UpdateBirthDate(futureDate));
    }

    [Fact]
    public void UpdateBirthDate_ShouldRejectDefaultDate()
    {
        var customer = CreateCustomer();

        Assert.Throws<ArgumentException>(
            () => customer.UpdateBirthDate(default(DateOnly)));
    }

    [Fact]
    public void UpdateBirthDate_ShouldAllowRemoval()
    {
        var customer = CreateCustomer();

        customer.UpdateBirthDate(new DateOnly(1990, 5, 15));
        customer.UpdateBirthDate(null);

        Assert.Null(customer.BirthDate);
    }


    // ==========================================
    // FISCAL CODE TESTS
    // ==========================================

    [Fact]
    public void AssignFiscalCode_ShouldNormalizeValue()
    {
        var customer = CreateCustomer();

        customer.AssignFiscalCode(" rssmra90e15l682x ");

        Assert.Equal("RSSMRA90E15L682X", customer.FiscalCode);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("12345")]
    [InlineData("RSSMRA90E15L682!")]
    public void AssignFiscalCode_ShouldRejectInvalidValue(string? code)
    {
        var customer = CreateCustomer();

        Assert.Throws<ArgumentException>(
            () => customer.AssignFiscalCode(code!));
    }

    [Fact]
    public void RemoveFiscalCode_ShouldClearValue()
    {
        var customer = CreateCustomer();

        customer.AssignFiscalCode("RSSMRA90E15L682X");
        customer.RemoveFiscalCode();

        Assert.Null(customer.FiscalCode);
    }


    // ==========================================
    // EMAIL TESTS
    // ==========================================

    [Fact]
    public void AssignEmail_ShouldCreateEmailValueObject()
    {
        var customer = CreateCustomer();

        customer.AssignEmail("mario@example.com");

        Assert.NotNull(customer.Email);
        Assert.Equal("mario@example.com", customer.Email.Value);
    }

    [Fact]
    public void AssignEmail_ShouldRejectInvalidEmail()
    {
        var customer = CreateCustomer();

        Assert.Throws<ArgumentException>(
            () => customer.AssignEmail("invalid"));

        Assert.Null(customer.Email);
    }

    [Fact]
    public void RemoveEmail_ShouldClearEmail()
    {
        var customer = CreateCustomer();

        customer.AssignEmail("mario@example.com");
        customer.RemoveEmail();

        Assert.Null(customer.Email);
    }


    // ==========================================
    // PHONE NUMBER TESTS
    // ==========================================

    [Fact]
    public void AssignPhoneNumber_ShouldNormalizeValue()
    {
        var customer = CreateCustomer();

        customer.AssignPhoneNumber("+39 333 1234567");

        Assert.NotNull(customer.PhoneNumber);
        Assert.Equal("+393331234567", customer.PhoneNumber.Value);
    }

    [Fact]
    public void AssignPhoneNumber_ShouldRejectInvalidValue()
    {
        var customer = CreateCustomer();

        Assert.Throws<ArgumentException>(
            () => customer.AssignPhoneNumber("invalid"));

        Assert.Null(customer.PhoneNumber);
    }

    [Fact]
    public void RemovePhoneNumber_ShouldClearValue()
    {
        var customer = CreateCustomer();

        customer.AssignPhoneNumber("+393331234567");
        customer.RemovePhoneNumber();

        Assert.Null(customer.PhoneNumber);
    }


    // ==========================================
    // ADDRESS TESTS
    // ==========================================

    [Fact]
    public void UpdateResidenceAddress_ShouldAssignAddress()
    {
        var customer = CreateCustomer();
        var address = CreateAddress();

        customer.UpdateResidenceAddress(address);

        Assert.Equal(address, customer.ResidenceAddress);
    }

    [Fact]
    public void UpdateBillingAddress_ShouldAssignAddress()
    {
        var customer = CreateCustomer();
        var address = CreateAddress();

        customer.UpdateBillingAddress(address);

        Assert.Equal(address, customer.BillingAddress);
    }

    [Fact]
    public void UpdateShippingAddress_ShouldAssignAddress()
    {
        var customer = CreateCustomer();
        var address = CreateAddress();

        customer.UpdateShippingAddress(address);

        Assert.Equal(address, customer.ShippingAddress);
    }

    [Fact]
    public void UpdateResidenceAddress_ShouldRejectNull()
    {
        var customer = CreateCustomer();

        Assert.Throws<ArgumentNullException>(
            () => customer.UpdateResidenceAddress(null!));
    }

    [Fact]
    public void UpdateBillingAddress_ShouldRejectNull()
    {
        var customer = CreateCustomer();

        Assert.Throws<ArgumentNullException>(
            () => customer.UpdateBillingAddress(null!));
    }

    [Fact]
    public void UpdateShippingAddress_ShouldRejectNull()
    {
        var customer = CreateCustomer();

        Assert.Throws<ArgumentNullException>(
            () => customer.UpdateShippingAddress(null!));
    }

    [Fact]
    public void RemoveResidenceAddress_ShouldClearValue()
    {
        var customer = CreateCustomer();

        customer.UpdateResidenceAddress(CreateAddress());
        customer.RemoveResidenceAddress();

        Assert.Null(customer.ResidenceAddress);
    }

    [Fact]
    public void RemoveBillingAddress_ShouldClearValue()
    {
        var customer = CreateCustomer();

        customer.UpdateBillingAddress(CreateAddress());
        customer.RemoveBillingAddress();

        Assert.Null(customer.BillingAddress);
    }

    [Fact]
    public void RemoveShippingAddress_ShouldClearValue()
    {
        var customer = CreateCustomer();

        customer.UpdateShippingAddress(CreateAddress());
        customer.RemoveShippingAddress();

        Assert.Null(customer.ShippingAddress);
    }

    [Fact]
    public void UseResidenceAsBillingAddress_ShouldCopyValue()
    {
        var customer = CreateCustomer();

        customer.UpdateResidenceAddress(CreateAddress());
        customer.UseResidenceAsBillingAddress();

        Assert.Equal(
            customer.ResidenceAddress,
            customer.BillingAddress);
    }

    [Fact]
    public void UseResidenceAsShippingAddress_ShouldCopyValue()
    {
        var customer = CreateCustomer();

        customer.UpdateResidenceAddress(CreateAddress());
        customer.UseResidenceAsShippingAddress();

        Assert.Equal(
            customer.ResidenceAddress,
            customer.ShippingAddress);
    }

    [Fact]
    public void UseResidenceAsBillingAddress_ShouldRejectMissingResidence()
    {
        var customer = CreateCustomer();

        Assert.Throws<InvalidOperationException>(
            () => customer.UseResidenceAsBillingAddress());
    }

    [Fact]
    public void UseResidenceAsShippingAddress_ShouldRejectMissingResidence()
    {
        var customer = CreateCustomer();

        Assert.Throws<InvalidOperationException>(
            () => customer.UseResidenceAsShippingAddress());
    }

    [Fact]
    public void UpdateResidenceAddress_ShouldNotChangeBillingAddress()
    {
        var customer = CreateCustomer();
        var originalAddress = CreateAddress();

        customer.UpdateResidenceAddress(originalAddress);
        customer.UseResidenceAsBillingAddress();

        customer.UpdateResidenceAddress(
            new Address("Via Milano", "20", "21100", "Varese", "VA"));

        Assert.Equal(originalAddress, customer.BillingAddress);

        Assert.NotEqual(
            customer.ResidenceAddress,
            customer.BillingAddress);
    }


    // ==========================================
    // MARKETING CONSENT TESTS
    // ==========================================

    [Fact]
    public void GrantMarketingConsent_ShouldEnableConsent()
    {
        var customer = CreateCustomer();

        customer.GrantMarketingConsent();

        Assert.True(customer.MarketingConsent);
        Assert.NotNull(customer.MarketingConsentUpdatedAt);
    }

    [Fact]
    public void GrantMarketingConsent_ShouldBeIdempotent()
    {
        var customer = CreateCustomer();

        customer.GrantMarketingConsent();

        var timestamp = customer.MarketingConsentUpdatedAt;

        customer.GrantMarketingConsent();

        Assert.Equal(timestamp, customer.MarketingConsentUpdatedAt);
    }

    [Fact]
    public void RevokeMarketingConsent_ShouldDisableConsent()
    {
        var customer = CreateCustomer();

        customer.GrantMarketingConsent();
        customer.RevokeMarketingConsent();

        Assert.False(customer.MarketingConsent);
        Assert.NotNull(customer.MarketingConsentUpdatedAt);
    }

    [Fact]
    public void RevokeMarketingConsent_ShouldBeIdempotent()
    {
        var customer = CreateCustomer();

        customer.RevokeMarketingConsent();

        Assert.False(customer.MarketingConsent);
        Assert.Null(customer.MarketingConsentUpdatedAt);
    }


    // ==========================================
    // CUSTOMER STATUS TESTS
    // ==========================================

    [Fact]
    public void Deactivate_ShouldSetInactiveStatus()
    {
        var customer = CreateCustomer();

        customer.Deactivate();

        Assert.Equal(CustomerStatus.Inactive, customer.Status);
    }

    [Fact]
    public void Deactivate_ShouldRejectInactiveCustomer()
    {
        var customer = CreateCustomer();

        customer.Deactivate();

        Assert.Throws<InvalidOperationException>(
            () => customer.Deactivate());
    }

    [Fact]
    public void Activate_ShouldReactivateInactiveCustomer()
    {
        var customer = CreateCustomer();

        customer.Deactivate();
        customer.Activate();

        Assert.Equal(CustomerStatus.Active, customer.Status);
    }

    [Fact]
    public void Activate_ShouldRejectActiveCustomer()
    {
        var customer = CreateCustomer();

        Assert.Throws<InvalidOperationException>(
            () => customer.Activate());
    }

    [Fact]
    public void Archive_ShouldSetArchivedStatus()
    {
        var customer = CreateCustomer();

        customer.Archive();

        Assert.Equal(CustomerStatus.Archived, customer.Status);
    }

    [Fact]
    public void Archive_ShouldAllowInactiveCustomer()
    {
        var customer = CreateCustomer();

        customer.Deactivate();
        customer.Archive();

        Assert.Equal(CustomerStatus.Archived, customer.Status);
    }

    [Fact]
    public void Archive_ShouldRevokeMarketingConsent()
    {
        var customer = CreateCustomer();

        customer.GrantMarketingConsent();
        customer.Archive();

        Assert.False(customer.MarketingConsent);
    }

    [Fact]
    public void Archive_ShouldRejectAlreadyArchivedCustomer()
    {
        var customer = CreateCustomer();

        customer.Archive();

        Assert.Throws<InvalidOperationException>(
            () => customer.Archive());
    }

    [Fact]
    public void Activate_ShouldRejectArchivedCustomer()
    {
        var customer = CreateCustomer();

        customer.Archive();

        Assert.Throws<InvalidOperationException>(
            () => customer.Activate());
    }

    [Fact]
    public void Deactivate_ShouldRejectArchivedCustomer()
    {
        var customer = CreateCustomer();

        customer.Archive();

        Assert.Throws<InvalidOperationException>(
            () => customer.Deactivate());
    }


    // ==========================================
    // ARCHIVED CUSTOMER PROTECTION
    // ==========================================

    [Fact]
    public void ArchivedCustomer_ShouldRejectModifications()
    {
        var customer = CreateCustomer();
        var address = CreateAddress();

        customer.Archive();

        Assert.Throws<InvalidOperationException>(
            () => customer.UpdateName("Luigi", "Verdi"));

        Assert.Throws<InvalidOperationException>(
            () => customer.AssignEmail("luigi@example.com"));

        Assert.Throws<InvalidOperationException>(
            () => customer.AssignPhoneNumber("3331234567"));

        Assert.Throws<InvalidOperationException>(
            () => customer.UpdateBirthDate(new DateOnly(1990, 1, 1)));

        Assert.Throws<InvalidOperationException>(
            () => customer.AssignFiscalCode("RSSMRA90E15L682X"));

        Assert.Throws<InvalidOperationException>(
            () => customer.UpdateResidenceAddress(address));

        Assert.Throws<InvalidOperationException>(
            () => customer.UpdateBillingAddress(address));

        Assert.Throws<InvalidOperationException>(
            () => customer.UpdateShippingAddress(address));

        Assert.Throws<InvalidOperationException>(
            () => customer.UpdateNotes("New notes"));

        Assert.Throws<InvalidOperationException>(
            () => customer.GrantMarketingConsent());

        Assert.Throws<InvalidOperationException>(
            () => customer.RemoveEmail());

        Assert.Throws<InvalidOperationException>(
            () => customer.RemovePhoneNumber());

        Assert.Throws<InvalidOperationException>(
            () => customer.RemoveFiscalCode());

        Assert.Throws<InvalidOperationException>(
            () => customer.RemoveResidenceAddress());

        Assert.Throws<InvalidOperationException>(
            () => customer.RemoveBillingAddress());

        Assert.Throws<InvalidOperationException>(
            () => customer.RemoveShippingAddress());

        Assert.Throws<InvalidOperationException>(
            () => customer.UseResidenceAsBillingAddress());

        Assert.Throws<InvalidOperationException>(
            () => customer.UseResidenceAsShippingAddress());
    }


    // ==========================================
    // NOTES TESTS
    // ==========================================

    [Fact]
    public void UpdateNotes_ShouldNormalizeValue()
    {
        var customer = CreateCustomer();

        customer.UpdateNotes(" Interested in a puppy ");

        Assert.Equal("Interested in a puppy", customer.Notes);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void UpdateNotes_ShouldNormalizeEmptyValue(string? notes)
    {
        var customer = CreateCustomer();

        customer.UpdateNotes("Previous notes");
        customer.UpdateNotes(notes);

        Assert.Null(customer.Notes);
    }


    // ==========================================
    // CALCULATED VALUES TESTS
    // ==========================================

    [Fact]
    public void GetFullName_ShouldReturnCombinedName()
    {
        var customer = CreateCustomer();

        Assert.Equal("Mario Rossi", customer.GetFullName());
    }

    [Fact]
    public void GetAge_ShouldReturnNullWithoutBirthDate()
    {
        var customer = CreateCustomer();

        Assert.Null(customer.GetAge());
    }

    [Fact]
    public void GetAge_ShouldReturnCorrectAge()
    {
        var customer = CreateCustomer();

        var today = DateOnly.FromDateTime(DateTime.Today);

        customer.UpdateBirthDate(today.AddYears(-30));

        Assert.Equal(30, customer.GetAge());
    }

    [Fact]
    public void HasContactInformation_ShouldReturnFalseWithoutContacts()
    {
        var customer = CreateCustomer();

        Assert.False(customer.HasContactInformation());
    }

    [Fact]
    public void HasContactInformation_ShouldReturnTrueWithEmail()
    {
        var customer = CreateCustomer();

        customer.AssignEmail("mario@example.com");

        Assert.True(customer.HasContactInformation());
    }

    [Fact]
    public void HasContactInformation_ShouldReturnTrueWithPhoneNumber()
    {
        var customer = CreateCustomer();

        customer.AssignPhoneNumber("3331234567");

        Assert.True(customer.HasContactInformation());
    }

    [Fact]
    public void HasContactInformation_ShouldReturnFalseAfterRemoval()
    {
        var customer = CreateCustomer();

        customer.AssignEmail("mario@example.com");
        customer.AssignPhoneNumber("3331234567");

        customer.RemoveEmail();
        customer.RemovePhoneNumber();

        Assert.False(customer.HasContactInformation());
    }


    // ==========================================
    // AUDIT TESTS
    // ==========================================

    [Fact]
    public void Modification_ShouldUpdateTimestamp()
    {
        var customer = CreateCustomer();

        customer.UpdateNotes("New notes");

        Assert.NotNull(customer.UpdatedAt);

        Assert.True(
            customer.UpdatedAt.Value >= customer.CreatedAt);
    }

    [Fact]
    public void InvalidModification_ShouldPreservePreviousState()
    {
        var customer = CreateCustomer();

        customer.AssignEmail("mario@example.com");

        var previousTimestamp = customer.UpdatedAt;

        Assert.Throws<ArgumentException>(
            () => customer.AssignEmail("invalid"));

        Assert.Equal(
            "mario@example.com",
            customer.Email!.Value);

        Assert.Equal(previousTimestamp, customer.UpdatedAt);
    }
}
