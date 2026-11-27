
using IlRegnoDorato.Domain.Dogs.Entities;
using IlRegnoDorato.Domain.Dogs.Enums;

namespace IlRegnoDorato.Tests.Tests;

public class DogOwnershipTests
{
    // ==========================================
    // TEST HELPERS
    // ==========================================

    private static readonly DateOnly StartDate =
        new DateOnly(2024, 1, 1);

    private static DogOwnership CreateKennelOwnership()
    {
        return new DogOwnership(
            Guid.NewGuid(),
            null,
            DogOwnershipType.Kennel,
            StartDate,
            OwnershipStartReason.Birth);
    }

    private static DogOwnership CreateCustomerOwnership()
    {
        return new DogOwnership(
            Guid.NewGuid(),
            Guid.NewGuid(),
            DogOwnershipType.Customer,
            StartDate,
            OwnershipStartReason.Purchase);
    }


    // ==========================================
    // CONSTRUCTOR TESTS
    // ==========================================

    [Fact]
    public void Constructor_ShouldCreateKennelOwnership()
    {
        var dogId = Guid.NewGuid();

        var ownership = new DogOwnership(
            dogId,
            null,
            DogOwnershipType.Kennel,
            StartDate,
            OwnershipStartReason.Birth);

        Assert.NotEqual(Guid.Empty, ownership.Id);
        Assert.Equal(dogId, ownership.DogId);
        Assert.Null(ownership.CustomerId);
        Assert.Equal(
            DogOwnershipType.Kennel,
            ownership.OwnershipType);
        Assert.Equal(StartDate, ownership.StartDate);
        Assert.Equal(
            OwnershipStartReason.Birth,
            ownership.StartReason);
        Assert.True(ownership.IsActive);
        Assert.Null(ownership.EndDate);
        Assert.Null(ownership.EndReason);
        Assert.Null(ownership.Notes);
        Assert.Null(ownership.UpdatedAt);
        Assert.NotEqual(default, ownership.CreatedAt);
    }

    [Fact]
    public void Constructor_ShouldCreateCustomerOwnership()
    {
        var dogId = Guid.NewGuid();
        var customerId = Guid.NewGuid();

        var ownership = new DogOwnership(
            dogId,
            customerId,
            DogOwnershipType.Customer,
            StartDate,
            OwnershipStartReason.Purchase);

        Assert.Equal(dogId, ownership.DogId);
        Assert.Equal(customerId, ownership.CustomerId);
        Assert.Equal(
            DogOwnershipType.Customer,
            ownership.OwnershipType);
        Assert.True(ownership.IsActive);
    }

    [Fact]
    public void Constructor_ShouldCreateExternalOwnership()
    {
        var ownership = new DogOwnership(
            Guid.NewGuid(),
            null,
            DogOwnershipType.External,
            StartDate,
            OwnershipStartReason.InitialRegistration);

        Assert.Equal(
            DogOwnershipType.External,
            ownership.OwnershipType);

        Assert.Null(ownership.CustomerId);
        Assert.True(ownership.IsActive);
    }

    [Fact]
    public void Constructor_ShouldGenerateUniqueIds()
    {
        var first = CreateKennelOwnership();
        var second = CreateKennelOwnership();

        Assert.NotEqual(first.Id, second.Id);
    }


    // ==========================================
    // IDENTIFIER VALIDATION TESTS
    // ==========================================

    [Fact]
    public void Constructor_ShouldRejectEmptyDogId()
    {
        Assert.Throws<ArgumentException>(() =>
            new DogOwnership(
                Guid.Empty,
                null,
                DogOwnershipType.Kennel,
                StartDate,
                OwnershipStartReason.Birth));
    }

    [Fact]
    public void Constructor_ShouldRejectMissingCustomerId()
    {
        Assert.Throws<ArgumentException>(() =>
            new DogOwnership(
                Guid.NewGuid(),
                null,
                DogOwnershipType.Customer,
                StartDate,
                OwnershipStartReason.Purchase));
    }

    [Fact]
    public void Constructor_ShouldRejectEmptyCustomerId()
    {
        Assert.Throws<ArgumentException>(() =>
            new DogOwnership(
                Guid.NewGuid(),
                Guid.Empty,
                DogOwnershipType.Customer,
                StartDate,
                OwnershipStartReason.Purchase));
    }

    [Theory]
    [InlineData(DogOwnershipType.Kennel)]
    [InlineData(DogOwnershipType.External)]
    public void Constructor_ShouldRejectUnexpectedCustomerId(
        DogOwnershipType ownershipType)
    {
        Assert.Throws<ArgumentException>(() =>
            new DogOwnership(
                Guid.NewGuid(),
                Guid.NewGuid(),
                ownershipType,
                StartDate,
                OwnershipStartReason.InitialRegistration));
    }


    // ==========================================
    // ENUM VALIDATION TESTS
    // ==========================================

    [Theory]
    [InlineData(DogOwnershipType.Unknown)]
    [InlineData((DogOwnershipType)(-1))]
    [InlineData((DogOwnershipType)999)]
    public void Constructor_ShouldRejectInvalidOwnershipType(
        DogOwnershipType ownershipType)
    {
        Assert.Throws<ArgumentException>(() =>
            new DogOwnership(
                Guid.NewGuid(),
                null,
                ownershipType,
                StartDate,
                OwnershipStartReason.Birth));
    }

    [Theory]
    [InlineData(OwnershipStartReason.Unknown)]
    [InlineData(OwnershipStartReason.Birth)]
    [InlineData(OwnershipStartReason.Purchase)]
    [InlineData(OwnershipStartReason.Transfer)]
    [InlineData(OwnershipStartReason.Adoption)]
    [InlineData(OwnershipStartReason.Return)]
    [InlineData(OwnershipStartReason.InitialRegistration)]
    public void Constructor_ShouldAcceptDefinedStartReason(
        OwnershipStartReason startReason)
    {
        var ownership = new DogOwnership(
            Guid.NewGuid(),
            null,
            DogOwnershipType.Kennel,
            StartDate,
            startReason);

        Assert.Equal(startReason, ownership.StartReason);
    }

    [Theory]
    [InlineData((OwnershipStartReason)(-1))]
    [InlineData((OwnershipStartReason)999)]
    public void Constructor_ShouldRejectInvalidStartReason(
        OwnershipStartReason startReason)
    {
        Assert.Throws<ArgumentException>(() =>
            new DogOwnership(
                Guid.NewGuid(),
                null,
                DogOwnershipType.Kennel,
                StartDate,
                startReason));
    }


    // ==========================================
    // START DATE VALIDATION TESTS
    // ==========================================

    [Fact]
    public void Constructor_ShouldRejectDefaultStartDate()
    {
        Assert.Throws<ArgumentException>(() =>
            new DogOwnership(
                Guid.NewGuid(),
                null,
                DogOwnershipType.Kennel,
                default,
                OwnershipStartReason.Birth));
    }

    [Fact]
    public void Constructor_ShouldRejectFutureStartDate()
    {
        var futureDate =
            DateOnly.FromDateTime(DateTime.Today).AddDays(1);

        Assert.Throws<ArgumentException>(() =>
            new DogOwnership(
                Guid.NewGuid(),
                null,
                DogOwnershipType.Kennel,
                futureDate,
                OwnershipStartReason.Birth));
    }

    [Fact]
    public void Constructor_ShouldAcceptTodayAsStartDate()
    {
        var today =
            DateOnly.FromDateTime(DateTime.Today);

        var ownership = new DogOwnership(
            Guid.NewGuid(),
            null,
            DogOwnershipType.Kennel,
            today,
            OwnershipStartReason.InitialRegistration);

        Assert.Equal(today, ownership.StartDate);
    }


    // ==========================================
    // END OWNERSHIP TESTS
    // ==========================================

    [Fact]
    public void EndOwnership_ShouldCloseOwnership()
    {
        var ownership = CreateKennelOwnership();
        var endDate = StartDate.AddDays(60);

        ownership.EndOwnership(
            endDate,
            OwnershipEndReason.Sale);

        Assert.False(ownership.IsActive);
        Assert.Equal(endDate, ownership.EndDate);
        Assert.Equal(
            OwnershipEndReason.Sale,
            ownership.EndReason);
        Assert.NotNull(ownership.UpdatedAt);
    }

    [Fact]
    public void EndOwnership_ShouldRejectAlreadyClosedOwnership()
    {
        var ownership = CreateKennelOwnership();

        ownership.EndOwnership(
            StartDate.AddDays(30),
            OwnershipEndReason.Sale);

        Assert.Throws<InvalidOperationException>(() =>
            ownership.EndOwnership(
                StartDate.AddDays(60),
                OwnershipEndReason.Transfer));
    }

    [Fact]
    public void EndOwnership_ShouldRejectDateBeforeStart()
    {
        var ownership = CreateKennelOwnership();

        Assert.Throws<ArgumentException>(() =>
            ownership.EndOwnership(
                StartDate.AddDays(-1),
                OwnershipEndReason.Sale));

        Assert.True(ownership.IsActive);
    }

    [Fact]
    public void EndOwnership_ShouldRejectFutureDate()
    {
        var ownership = CreateKennelOwnership();

        var futureDate =
            DateOnly.FromDateTime(DateTime.Today).AddDays(1);

        Assert.Throws<ArgumentException>(() =>
            ownership.EndOwnership(
                futureDate,
                OwnershipEndReason.Sale));
    }

    [Fact]
    public void EndOwnership_ShouldAllowSameDayClosure()
    {
        var ownership = CreateKennelOwnership();

        ownership.EndOwnership(
            StartDate,
            OwnershipEndReason.Sale);

        Assert.False(ownership.IsActive);
        Assert.Equal(StartDate, ownership.EndDate);
        Assert.Equal(0, ownership.GetDurationInDays());
    }

    [Fact]
    public void EndOwnership_ShouldAllowToday()
    {
        var ownership = CreateKennelOwnership();

        var today =
            DateOnly.FromDateTime(DateTime.Today);

        ownership.EndOwnership(
            today,
            OwnershipEndReason.Sale);

        Assert.Equal(today, ownership.EndDate);
    }

    [Theory]
    [InlineData(OwnershipEndReason.Sale)]
    [InlineData(OwnershipEndReason.Transfer)]
    [InlineData(OwnershipEndReason.Return)]
    [InlineData(OwnershipEndReason.Death)]
    [InlineData(OwnershipEndReason.Adoption)]
    [InlineData(OwnershipEndReason.Other)]
    public void EndOwnership_ShouldAcceptDefinedEndReason(
        OwnershipEndReason reason)
    {
        var ownership = CreateKennelOwnership();

        ownership.EndOwnership(
            StartDate.AddDays(30),
            reason);

        Assert.Equal(reason, ownership.EndReason);
        Assert.False(ownership.IsActive);
    }

    [Theory]
    [InlineData((OwnershipEndReason)0)]
    [InlineData((OwnershipEndReason)(-1))]
    [InlineData((OwnershipEndReason)999)]
    public void EndOwnership_ShouldRejectInvalidEndReason(
        OwnershipEndReason reason)
    {
        var ownership = CreateKennelOwnership();

        Assert.Throws<ArgumentException>(() =>
            ownership.EndOwnership(
                StartDate.AddDays(30),
                reason));
    }


    // ==========================================
    // DURATION TESTS
    // ==========================================

    [Fact]
    public void GetDurationInDays_ShouldCalculateActiveOwnership()
    {
        var ownership = CreateKennelOwnership();

        var today =
            DateOnly.FromDateTime(DateTime.Today);

        int expected =
            today.DayNumber - StartDate.DayNumber;

        Assert.Equal(
            expected,
            ownership.GetDurationInDays());
    }

    [Fact]
    public void GetDurationInDays_ShouldCalculateClosedOwnership()
    {
        var ownership = CreateKennelOwnership();

        ownership.EndOwnership(
            StartDate.AddDays(90),
            OwnershipEndReason.Sale);

        Assert.Equal(
            90,
            ownership.GetDurationInDays());
    }

    [Fact]
    public void GetDurationInDays_ShouldHandleLeapYear()
    {
        var ownership = new DogOwnership(
            Guid.NewGuid(),
            null,
            DogOwnershipType.Kennel,
            new DateOnly(2024, 2, 28),
            OwnershipStartReason.Birth);

        ownership.EndOwnership(
            new DateOnly(2024, 3, 1),
            OwnershipEndReason.Sale);

        Assert.Equal(2, ownership.GetDurationInDays());
    }


    // ==========================================
    // TEMPORAL INTERVAL TESTS
    // ==========================================

    [Fact]
    public void WasActiveOn_ShouldReturnFalseBeforeStartDate()
    {
        var ownership = CreateKennelOwnership();

        Assert.False(
            ownership.WasActiveOn(StartDate.AddDays(-1)));
    }

    [Fact]
    public void WasActiveOn_ShouldReturnTrueOnStartDate()
    {
        var ownership = CreateKennelOwnership();

        Assert.True(
            ownership.WasActiveOn(StartDate));
    }

    [Fact]
    public void WasActiveOn_ShouldReturnTrueDuringOwnership()
    {
        var ownership = CreateKennelOwnership();

        ownership.EndOwnership(
            StartDate.AddDays(60),
            OwnershipEndReason.Sale);

        Assert.True(
            ownership.WasActiveOn(StartDate.AddDays(30)));
    }

    [Fact]
    public void WasActiveOn_ShouldReturnTrueBeforeEndDate()
    {
        var ownership = CreateKennelOwnership();

        ownership.EndOwnership(
            StartDate.AddDays(60),
            OwnershipEndReason.Sale);

        Assert.True(
            ownership.WasActiveOn(StartDate.AddDays(59)));
    }

    [Fact]
    public void WasActiveOn_ShouldReturnFalseOnEndDate()
    {
        var ownership = CreateKennelOwnership();

        ownership.EndOwnership(
            StartDate.AddDays(60),
            OwnershipEndReason.Sale);

        Assert.False(
            ownership.WasActiveOn(StartDate.AddDays(60)));
    }

    [Fact]
    public void WasActiveOn_ShouldReturnFalseAfterEndDate()
    {
        var ownership = CreateKennelOwnership();

        ownership.EndOwnership(
            StartDate.AddDays(60),
            OwnershipEndReason.Sale);

        Assert.False(
            ownership.WasActiveOn(StartDate.AddDays(61)));
    }

    [Fact]
    public void WasActiveOn_ShouldReturnFalseForEmptyInterval()
    {
        var ownership = CreateKennelOwnership();

        ownership.EndOwnership(
            StartDate,
            OwnershipEndReason.Sale);

        Assert.False(
            ownership.WasActiveOn(StartDate));
    }

    [Fact]
    public void WasActiveOn_ShouldHandleOpenInterval()
    {
        var ownership = CreateKennelOwnership();

        Assert.True(
            ownership.WasActiveOn(StartDate.AddDays(100)));
    }


    // ==========================================
    // CUSTOMER RELATIONSHIP TESTS
    // ==========================================

    [Fact]
    public void BelongsToCustomer_ShouldReturnTrueForCorrectCustomer()
    {
        var ownership = CreateCustomerOwnership();

        Assert.True(
            ownership.BelongsToCustomer(
                ownership.CustomerId!.Value));
    }

    [Fact]
    public void BelongsToCustomer_ShouldReturnFalseForDifferentCustomer()
    {
        var ownership = CreateCustomerOwnership();

        Assert.False(
            ownership.BelongsToCustomer(Guid.NewGuid()));
    }

    [Fact]
    public void BelongsToCustomer_ShouldReturnFalseForKennelOwnership()
    {
        var ownership = CreateKennelOwnership();

        Assert.False(
            ownership.BelongsToCustomer(Guid.NewGuid()));
    }

    [Fact]
    public void BelongsToCustomer_ShouldReturnFalseForExternalOwnership()
    {
        var ownership = new DogOwnership(
            Guid.NewGuid(),
            null,
            DogOwnershipType.External,
            StartDate,
            OwnershipStartReason.InitialRegistration);

        Assert.False(
            ownership.BelongsToCustomer(Guid.NewGuid()));
    }

    [Fact]
    public void BelongsToCustomer_ShouldPreserveHistoricalRelationship()
    {
        var ownership = CreateCustomerOwnership();

        var customerId = ownership.CustomerId!.Value;

        ownership.EndOwnership(
            StartDate.AddDays(60),
            OwnershipEndReason.Transfer);

        Assert.False(ownership.IsActive);
        Assert.True(ownership.BelongsToCustomer(customerId));
    }


    // ==========================================
    // NOTES TESTS
    // ==========================================

    [Fact]
    public void UpdateNotes_ShouldNormalizeValue()
    {
        var ownership = CreateKennelOwnership();

        ownership.UpdateNotes("  Initial registration  ");

        Assert.Equal(
            "Initial registration",
            ownership.Notes);

        Assert.NotNull(ownership.UpdatedAt);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void UpdateNotes_ShouldNormalizeEmptyValue(
        string? notes)
    {
        var ownership = CreateKennelOwnership();

        ownership.UpdateNotes("Previous notes");
        ownership.UpdateNotes(notes);

        Assert.Null(ownership.Notes);
    }

    [Fact]
    public void UpdateNotes_ShouldAllowClosedOwnership()
    {
        var ownership = CreateKennelOwnership();

        ownership.EndOwnership(
            StartDate.AddDays(30),
            OwnershipEndReason.Sale);

        ownership.UpdateNotes("Historical information");

        Assert.Equal(
            "Historical information",
            ownership.Notes);

        Assert.False(ownership.IsActive);
    }


    // ==========================================
    // AUDIT AND STATE CONSISTENCY TESTS
    // ==========================================

    [Fact]
    public void Modification_ShouldUpdateTimestamp()
    {
        var ownership = CreateKennelOwnership();

        ownership.UpdateNotes("New notes");

        Assert.NotNull(ownership.UpdatedAt);

        Assert.True(
            ownership.UpdatedAt.Value >=
            ownership.CreatedAt);
    }

    [Fact]
    public void InvalidEndDate_ShouldPreserveState()
    {
        var ownership = CreateKennelOwnership();

        var previousTimestamp = ownership.UpdatedAt;

        Assert.Throws<ArgumentException>(() =>
            ownership.EndOwnership(
                StartDate.AddDays(-1),
                OwnershipEndReason.Sale));

        Assert.True(ownership.IsActive);
        Assert.Null(ownership.EndDate);
        Assert.Null(ownership.EndReason);
        Assert.Equal(
            previousTimestamp,
            ownership.UpdatedAt);
    }

    [Fact]
    public void InvalidEndReason_ShouldPreserveState()
    {
        var ownership = CreateKennelOwnership();

        var previousTimestamp = ownership.UpdatedAt;

        Assert.Throws<ArgumentException>(() =>
            ownership.EndOwnership(
                StartDate.AddDays(30),
                (OwnershipEndReason)999));

        Assert.True(ownership.IsActive);
        Assert.Null(ownership.EndDate);
        Assert.Null(ownership.EndReason);
        Assert.Equal(
            previousTimestamp,
            ownership.UpdatedAt);
    }

    [Fact]
    public void RepeatedClosure_ShouldPreserveOriginalEndInformation()
    {
        var ownership = CreateKennelOwnership();

        var originalEndDate = StartDate.AddDays(30);

        ownership.EndOwnership(
            originalEndDate,
            OwnershipEndReason.Sale);

        var previousTimestamp = ownership.UpdatedAt;

        Assert.Throws<InvalidOperationException>(() =>
            ownership.EndOwnership(
                StartDate.AddDays(60),
                OwnershipEndReason.Transfer));

        Assert.Equal(
            originalEndDate,
            ownership.EndDate);

        Assert.Equal(
            OwnershipEndReason.Sale,
            ownership.EndReason);

        Assert.Equal(
            previousTimestamp,
            ownership.UpdatedAt);
    }


    // ==========================================
    // OWNERSHIP TRANSFER SCENARIO
    // ==========================================

    [Fact]
    public void ConsecutiveOwnerships_ShouldNotOverlapOnTransferDate()
    {
        var dogId = Guid.NewGuid();
        var customerId = Guid.NewGuid();

        var transferDate = StartDate.AddDays(60);

        var kennelOwnership = new DogOwnership(
            dogId,
            null,
            DogOwnershipType.Kennel,
            StartDate,
            OwnershipStartReason.Birth);

        kennelOwnership.EndOwnership(
            transferDate,
            OwnershipEndReason.Sale);

        var customerOwnership = new DogOwnership(
            dogId,
            customerId,
            DogOwnershipType.Customer,
            transferDate,
            OwnershipStartReason.Purchase);

        Assert.Equal(
            kennelOwnership.DogId,
            customerOwnership.DogId);

        Assert.False(kennelOwnership.IsActive);
        Assert.True(customerOwnership.IsActive);

        Assert.True(
            kennelOwnership.WasActiveOn(
                transferDate.AddDays(-1)));

        Assert.False(
            customerOwnership.WasActiveOn(
                transferDate.AddDays(-1)));

        Assert.False(
            kennelOwnership.WasActiveOn(transferDate));

        Assert.True(
            customerOwnership.WasActiveOn(transferDate));
    }
}
