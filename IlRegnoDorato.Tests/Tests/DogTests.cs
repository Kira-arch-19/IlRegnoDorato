
using IlRegnoDorato.Domain.Dogs.Entities;
using IlRegnoDorato.Domain.Dogs.Enums;
using Xunit;

namespace IlRegnoDorato.Tests.Domain.Dogs;

public class DogTests
{
    private static Dog CreateDog()
    {
        return new Dog(
            "Golden Retriever",
            DogSex.Male,
            new DateOnly(2024, 1, 15)
        );
    }

    [Fact]
    public void Constructor_WithValidData_ShouldCreateDog()
    {
        // Arrange
        string breed = "Golden Retriever";
        DogSex sex = DogSex.Male;
        DateOnly birthDate = new(2024, 1, 15);

        // Act
        Dog dog = new Dog(breed, sex, birthDate);

        // Assert
        Assert.NotEqual(Guid.Empty, dog.Id);
        Assert.Equal(breed, dog.Breed);
        Assert.Equal(sex, dog.Sex);
        Assert.Equal(birthDate, dog.BirthDate);
        Assert.Null(dog.Name);
        Assert.Null(dog.Microchip);
        Assert.Null(dog.UpdatedAt);
    }

    [Fact]
    public void Constructor_ShouldInitializeDefaultStatuses()
    {
        Dog dog = CreateDog();

        Assert.Equal(DogLifeStatus.Alive, dog.LifeStatus);

        Assert.Equal(
            DogCommercialStatus.NotForSale,
            dog.CommercialStatus);

        Assert.Equal(
            DogBreedingStatus.NotEvaluated,
            dog.BreedingStatus);

        Assert.Equal(
            DogOwnershipType.Unknown,
            dog.OwnershipType);
    }

    [Fact]
    public void Constructor_ShouldGenerateUniqueIds()
    {
        Dog firstDog = CreateDog();
        Dog secondDog = CreateDog();

        Assert.NotEqual(firstDog.Id, secondDog.Id);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("    ")]
    [InlineData(null)]
    public void Constructor_WithInvalidBreed_ShouldThrow(
        string? breed)
    {
        Assert.Throws<ArgumentException>(() =>
            new Dog(
                breed!,
                DogSex.Male,
                new DateOnly(2024, 1, 15)
            ));
    }

    [Fact]
    public void Constructor_WithFutureBirthDate_ShouldThrow()
    {
        DateOnly futureDate = DateOnly.FromDateTime(
            DateTime.Today.AddDays(1));

        Assert.Throws<ArgumentException>(() =>
            new Dog(
                "Golden Retriever",
                DogSex.Male,
                futureDate
            ));
    }

    [Fact]
    public void Constructor_WithDefaultBirthDate_ShouldThrow()
    {
        Assert.Throws<ArgumentException>(() =>
            new Dog(
                "Golden Retriever",
                DogSex.Male,
                default
            ));
    }

    [Fact]
    public void Constructor_WithInvalidSex_ShouldThrow()
    {
        Assert.Throws<ArgumentException>(() =>
            new Dog(
                "Golden Retriever",
                (DogSex)999,
                new DateOnly(2024, 1, 15)
            ));
    }

    [Fact]
    public void AssignName_WithValidName_ShouldUpdateName()
    {
        Dog dog = CreateDog();

        dog.AssignName("Oliver");

        Assert.Equal("Oliver", dog.Name);
        Assert.NotNull(dog.UpdatedAt);
    }

    [Fact]
    public void AssignName_ShouldTrimWhitespace()
    {
        Dog dog = CreateDog();

        dog.AssignName("  Oliver  ");

        Assert.Equal("Oliver", dog.Name);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void AssignName_WithInvalidName_ShouldThrow(
        string? name)
    {
        Dog dog = CreateDog();

        Assert.Throws<ArgumentException>(() =>
            dog.AssignName(name!));

        Assert.Null(dog.Name);
        Assert.Null(dog.UpdatedAt);
    }

    [Fact]
    public void AssignMicrochip_WithValidCode_ShouldUpdateDog()
    {
        Dog dog = CreateDog();

        dog.AssignMicrochip("380260123456789");

        Assert.Equal(
            "380260123456789",
            dog.Microchip);

        Assert.NotNull(dog.UpdatedAt);
    }

    [Theory]
    [InlineData("")]
    [InlineData(null)]
    [InlineData("123456")]
    [InlineData("1234567890123456")]
    [InlineData("38026012345678A")]
    public void AssignMicrochip_WithInvalidCode_ShouldThrow(
        string? microchip)
    {
        Dog dog = CreateDog();

        Assert.Throws<ArgumentException>(() =>
            dog.AssignMicrochip(microchip!));

        Assert.Null(dog.Microchip);
    }

    [Fact]
    public void AssignMicrochip_ShouldTrimWhitespace()
    {
        Dog dog = CreateDog();

        dog.AssignMicrochip(" 380260123456789 ");

        Assert.Equal(
            "380260123456789",
            dog.Microchip);
    }

    [Fact]
    public void AssignPedigree_WithValidData_ShouldUpdateDog()
    {
        Dog dog = CreateDog();

        dog.AssignPedigree(
            "Oliver Il Regno Dorato",
            "LO123456");

        Assert.Equal(
            "Oliver Il Regno Dorato",
            dog.PedigreeName);

        Assert.Equal("LO123456", dog.PedigreeNumber);
    }

    [Fact]
    public void UpdateBreed_ShouldUpdateBreed()
    {
        Dog dog = CreateDog();

        dog.UpdateBreed("Labrador Retriever");

        Assert.Equal("Labrador Retriever", dog.Breed);
    }

    [Fact]
    public void UpdateSex_ShouldUpdateSex()
    {
        Dog dog = CreateDog();

        dog.UpdateSex(DogSex.Female);

        Assert.Equal(DogSex.Female, dog.Sex);
    }

    [Fact]
    public void UpdateBirthDate_ShouldUpdateBirthDate()
    {
        Dog dog = CreateDog();
        DateOnly newDate = new(2023, 5, 10);

        dog.UpdateBirthDate(newDate);

        Assert.Equal(newDate, dog.BirthDate);
    }

    [Fact]
    public void UpdateCoatColor_ShouldUpdateColor()
    {
        Dog dog = CreateDog();

        dog.UpdateCoatColor("Golden");

        Assert.Equal("Golden", dog.CoatColor);
    }

    [Fact]
    public void AssignCollarColor_ShouldUpdateColor()
    {
        Dog dog = CreateDog();

        dog.AssignCollarColor("Verde");

        Assert.Equal("Verde", dog.CollarColor);
    }

    [Fact]
    public void RemoveCollarColor_ShouldClearColor()
    {
        Dog dog = CreateDog();
        dog.AssignCollarColor("Verde");

        dog.RemoveCollarColor();

        Assert.Null(dog.CollarColor);
    }

    [Fact]
    public void UpdateNotes_ShouldNormalizeWhitespace()
    {
        Dog dog = CreateDog();

        dog.UpdateNotes("  Cucciolo socievole  ");

        Assert.Equal("Cucciolo socievole", dog.Notes);
    }

    [Fact]
    public void UpdateNotes_WithEmptyValue_ShouldClearNotes()
    {
        Dog dog = CreateDog();
        dog.UpdateNotes("Nota precedente");

        dog.UpdateNotes("   ");

        Assert.Null(dog.Notes);
    }

    [Fact]
    public void GetAgeInDays_ShouldReturnCorrectAge()
    {
        DateOnly today =
            DateOnly.FromDateTime(DateTime.Today);

        Dog dog = new Dog(
            "Golden Retriever",
            DogSex.Male,
            today.AddDays(-30));

        Assert.Equal(30, dog.GetAgeInDays());
    }

    [Fact]
    public void GetAgeInYears_ShouldReturnCorrectAge()
    {
        DateOnly today =
            DateOnly.FromDateTime(DateTime.Today);

        Dog dog = new Dog(
            "Golden Retriever",
            DogSex.Male,
            today.AddYears(-2));

        Assert.Equal(2, dog.GetAgeInYears());
    }
}
