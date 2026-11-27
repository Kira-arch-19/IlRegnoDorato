
using IlRegnoDorato.Domain.Dogs.Entities;
using IlRegnoDorato.Domain.Dogs.Enums;
using Xunit;

namespace IlRegnoDorato.Tests.Domain.Dogs;

public class DogLifeTests
{
    private static Dog CreateDog()
    {
        Dog dog = new Dog(
            "Golden Retriever",
            DogSex.Female,
            new DateOnly(2023, 1, 15));

        dog.AssignOwnershipType(
            DogOwnershipType.Kennel);

        return dog;
    }

    private static DateOnly Today =>
        DateOnly.FromDateTime(DateTime.Today);

    [Fact]
    public void MarkAsDeceased_ShouldUpdateLifeStatus()
    {
        Dog dog = CreateDog();

        dog.MarkAsDeceased(Today);

        Assert.Equal(
            DogLifeStatus.Deceased,
            dog.LifeStatus);

        Assert.Equal(Today, dog.DeathDate);
    }

    [Fact]
    public void MarkAsDeceased_WithFutureDate_ShouldThrow()
    {
        Dog dog = CreateDog();

        Assert.Throws<ArgumentException>(() =>
            dog.MarkAsDeceased(Today.AddDays(1)));
    }

    [Fact]
    public void MarkAsDeceased_WithDateBeforeBirth_ShouldThrow()
    {
        Dog dog = CreateDog();

        Assert.Throws<ArgumentException>(() =>
            dog.MarkAsDeceased(
                dog.BirthDate.AddDays(-1)));
    }

    [Fact]
    public void MarkAsDeceased_ShouldRemoveFromSale()
    {
        Dog dog = CreateDog();
        dog.MarkAsAvailable();

        dog.MarkAsDeceased(Today);

        Assert.Equal(
            DogCommercialStatus.NotForSale,
            dog.CommercialStatus);
    }

    [Fact]
    public void MarkAsDeceased_ShouldRetireBreedingDog()
    {
        Dog dog = CreateDog();
        dog.MarkAsBreedingCandidate();
        dog.ActivateBreeding();

        dog.MarkAsDeceased(Today);

        Assert.Equal(
            DogBreedingStatus.Retired,
            dog.BreedingStatus);
    }

    [Fact]
    public void MarkAsAvailable_WhenDeceased_ShouldThrow()
    {
        Dog dog = CreateDog();
        dog.MarkAsDeceased(Today);

        Assert.Throws<InvalidOperationException>(() =>
            dog.MarkAsAvailable());
    }

    [Fact]
    public void MarkAsBreedingCandidate_WhenDeceased_ShouldThrow()
    {
        Dog dog = CreateDog();
        dog.MarkAsDeceased(Today);

        Assert.Throws<InvalidOperationException>(() =>
            dog.MarkAsBreedingCandidate());
    }

    [Fact]
    public void MarkAsDeceased_WhenAlreadyDeceased_ShouldThrow()
    {
        Dog dog = CreateDog();
        dog.MarkAsDeceased(Today);

        Assert.Throws<InvalidOperationException>(() =>
            dog.MarkAsDeceased(Today));
    }
}
