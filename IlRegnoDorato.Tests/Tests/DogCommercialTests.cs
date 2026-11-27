
using IlRegnoDorato.Domain.Dogs.Entities;
using IlRegnoDorato.Domain.Dogs.Enums;
using Xunit;

namespace IlRegnoDorato.Tests.Domain.Dogs;

public class DogCommercialTests
{
    private static Dog CreateKennelDog()
    {
        Dog dog = new Dog(
            "Golden Retriever",
            DogSex.Male,
            new DateOnly(2024, 1, 15));

        dog.AssignOwnershipType(
            DogOwnershipType.Kennel);

        return dog;
    }

    [Fact]
    public void MarkAsAvailable_ShouldChangeStatus()
    {
        Dog dog = CreateKennelDog();

        dog.MarkAsAvailable();

        Assert.Equal(
            DogCommercialStatus.Available,
            dog.CommercialStatus);
    }

    [Fact]
    public void MarkAsAvailable_WithoutKennelOwnership_ShouldThrow()
    {
        Dog dog = new Dog(
            "Golden Retriever",
            DogSex.Male,
            new DateOnly(2024, 1, 15));

        Assert.Throws<InvalidOperationException>(() =>
            dog.MarkAsAvailable());
    }

    [Fact]
    public void Reserve_WhenAvailable_ShouldChangeStatus()
    {
        Dog dog = CreateKennelDog();
        dog.MarkAsAvailable();

        dog.Reserve();

        Assert.Equal(
            DogCommercialStatus.Reserved,
            dog.CommercialStatus);
    }

    [Fact]
    public void Reserve_WhenNotAvailable_ShouldThrow()
    {
        Dog dog = CreateKennelDog();

        Assert.Throws<InvalidOperationException>(() =>
            dog.Reserve());
    }

    [Fact]
    public void Reserve_WhenAlreadyReserved_ShouldThrow()
    {
        Dog dog = CreateKennelDog();
        dog.MarkAsAvailable();
        dog.Reserve();

        Assert.Throws<InvalidOperationException>(() =>
            dog.Reserve());
    }

    [Fact]
    public void CancelReservation_ShouldRestoreAvailability()
    {
        Dog dog = CreateKennelDog();
        dog.MarkAsAvailable();
        dog.Reserve();

        dog.CancelReservation();

        Assert.Equal(
            DogCommercialStatus.Available,
            dog.CommercialStatus);
    }

    [Fact]
    public void CancelReservation_WhenNotReserved_ShouldThrow()
    {
        Dog dog = CreateKennelDog();

        Assert.Throws<InvalidOperationException>(() =>
            dog.CancelReservation());
    }

    [Fact]
    public void MarkAsSold_ShouldTransferOwnership()
    {
        Dog dog = CreateKennelDog();
        dog.MarkAsAvailable();
        dog.Reserve();

        dog.MarkAsSold();

        Assert.Equal(
            DogCommercialStatus.Sold,
            dog.CommercialStatus);

        Assert.Equal(
            DogOwnershipType.Customer,
            dog.OwnershipType);
    }

    [Fact]
    public void MarkAsSold_WithoutReservation_ShouldThrow()
    {
        Dog dog = CreateKennelDog();
        dog.MarkAsAvailable();

        Assert.Throws<InvalidOperationException>(() =>
            dog.MarkAsSold());
    }

    [Fact]
    public void WithdrawFromSale_ShouldChangeStatus()
    {
        Dog dog = CreateKennelDog();
        dog.MarkAsAvailable();

        dog.WithdrawFromSale();

        Assert.Equal(
            DogCommercialStatus.NotForSale,
            dog.CommercialStatus);
    }

    [Fact]
    public void AssignOwnershipType_WhenReserved_ShouldThrow()
    {
        Dog dog = CreateKennelDog();
        dog.MarkAsAvailable();
        dog.Reserve();

        Assert.Throws<InvalidOperationException>(() =>
            dog.AssignOwnershipType(
                DogOwnershipType.External));
    }
}
