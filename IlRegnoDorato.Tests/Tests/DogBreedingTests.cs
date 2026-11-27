
using IlRegnoDorato.Domain.Dogs.Entities;
using IlRegnoDorato.Domain.Dogs.Enums;
using Xunit;

namespace IlRegnoDorato.Tests.Domain.Dogs;

public class DogBreedingTests
{
    private static Dog CreateDog(
        DogSex sex = DogSex.Female)
    {
        return new Dog(
            "Golden Retriever",
            sex,
            new DateOnly(2023, 1, 15));
    }

    [Fact]
    public void MarkAsBreedingCandidate_ShouldChangeStatus()
    {
        Dog dog = CreateDog();

        dog.MarkAsBreedingCandidate();

        Assert.Equal(
            DogBreedingStatus.Candidate,
            dog.BreedingStatus);
    }

    [Fact]
    public void ActivateBreeding_WhenCandidate_ShouldSucceed()
    {
        Dog dog = CreateDog();
        dog.MarkAsBreedingCandidate();

        dog.ActivateBreeding();

        Assert.Equal(
            DogBreedingStatus.Active,
            dog.BreedingStatus);
    }

    [Fact]
    public void ActivateBreeding_WithoutCandidateStatus_ShouldThrow()
    {
        Dog dog = CreateDog();

        Assert.Throws<InvalidOperationException>(() =>
            dog.ActivateBreeding());
    }

    [Fact]
    public void ActivateBreeding_WithUnknownSex_ShouldThrow()
    {
        Dog dog = CreateDog(DogSex.Unknown);
        dog.MarkAsBreedingCandidate();

        Assert.Throws<InvalidOperationException>(() =>
            dog.ActivateBreeding());
    }

    [Fact]
    public void RetireFromBreeding_ShouldChangeStatus()
    {
        Dog dog = CreateDog();
        dog.MarkAsBreedingCandidate();
        dog.ActivateBreeding();

        dog.RetireFromBreeding();

        Assert.Equal(
            DogBreedingStatus.Retired,
            dog.BreedingStatus);
    }

    [Fact]
    public void MarkAsNotEligibleForBreeding_ShouldChangeStatus()
    {
        Dog dog = CreateDog();

        dog.MarkAsNotEligibleForBreeding();

        Assert.Equal(
            DogBreedingStatus.NotEligible,
            dog.BreedingStatus);
    }

    [Fact]
    public void ActivateBreeding_WhenRetired_ShouldThrow()
    {
        Dog dog = CreateDog();
        dog.MarkAsBreedingCandidate();
        dog.ActivateBreeding();
        dog.RetireFromBreeding();

        Assert.Throws<InvalidOperationException>(() =>
            dog.ActivateBreeding());
    }
}
