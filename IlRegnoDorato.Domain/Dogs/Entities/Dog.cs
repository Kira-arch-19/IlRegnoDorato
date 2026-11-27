
using IlRegnoDorato.Domain.Dogs.Enums;

namespace IlRegnoDorato.Domain.Dogs.Entities;

public class Dog
{
    public Guid Id { get; private set; }

    public string? Name { get; private set; }

    public string? PedigreeName { get; private set; }

    public string Breed { get; private set; }

    public DogSex Sex { get; private set; }

    public DateOnly BirthDate { get; private set; }

    public string? Microchip { get; private set; }

    public string? PedigreeNumber { get; private set; }

    public string? CoatColor { get; private set; }

    public string? CollarColor { get; private set; }

    public string? Notes { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    public DateTimeOffset? UpdatedAt { get; private set; }

    public DogLifeStatus LifeStatus { get; private set; }

    public DogCommercialStatus CommercialStatus { get; private set; }

    public DogBreedingStatus BreedingStatus { get; private set; }

    public DogOwnershipType OwnershipType { get; private set; }

    public DateOnly? DeathDate { get; private set; }

    public Dog(string breed, DogSex sex, DateOnly birthDate)
    {
    ValidateBreed(breed);
    ValidateSex(sex);
    ValidateBirthDate(birthDate);

    Id = Guid.NewGuid();
    Breed = breed.Trim();
    Sex = sex;
    BirthDate = birthDate;

    LifeStatus = DogLifeStatus.Alive;
    CommercialStatus = DogCommercialStatus.NotForSale;
    BreedingStatus = DogBreedingStatus.NotEvaluated;
    OwnershipType = DogOwnershipType.Unknown;

    CreatedAt = DateTimeOffset.UtcNow;
    }

    // ==========================================
    // DOMAIN METHODS
    // ==========================================

    public void AssignName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException(
                "Il nome non può essere vuoto.",
                nameof(name));

        Name = name.Trim();

        MarkAsUpdated();
    }


    public void AssignMicrochip(string microchip)
    {
        if (string.IsNullOrWhiteSpace(microchip))
            throw new ArgumentException(
                "Il microchip è obbligatorio.",
                nameof(microchip));

        microchip = microchip.Trim();

        if (microchip.Length != 15 ||
            !microchip.All(char.IsAsciiDigit))
            throw new ArgumentException(
                "Il microchip deve contenere 15 cifre.",
                nameof(microchip));

        Microchip = microchip;

        MarkAsUpdated();
    }


    public void AssignPedigree(
        string pedigreeName,
        string pedigreeNumber)
    {
        if (string.IsNullOrWhiteSpace(pedigreeName))
            throw new ArgumentException(
                "Il nome del pedigree è obbligatorio.",
                nameof(pedigreeName));

        if (string.IsNullOrWhiteSpace(pedigreeNumber))
            throw new ArgumentException(
                "Il numero del pedigree è obbligatorio.",
                nameof(pedigreeNumber));

        PedigreeName = pedigreeName.Trim();
        PedigreeNumber = pedigreeNumber.Trim();

        MarkAsUpdated();
    }


    public void UpdateBreed(string breed)
    {
        ValidateBreed(breed);

        Breed = breed.Trim();

        MarkAsUpdated();
    }


    public void UpdateSex(DogSex sex)
    {
        ValidateSex(sex);

        Sex = sex;

        MarkAsUpdated();
    }


    public void UpdateBirthDate(DateOnly birthDate)
    {
        ValidateBirthDate(birthDate);

        BirthDate = birthDate;

        MarkAsUpdated();
    }


    public void UpdateCoatColor(string? coatColor)
    {
        CoatColor = NormalizeOptionalString(coatColor);

        MarkAsUpdated();
    }


    public void AssignCollarColor(string collarColor)
    {
        if (string.IsNullOrWhiteSpace(collarColor))
            throw new ArgumentException(
                "Il colore del collare è obbligatorio.",
                nameof(collarColor));

        CollarColor = collarColor.Trim();

        MarkAsUpdated();
    }


    public void RemoveCollarColor()
    {
        CollarColor = null;

        MarkAsUpdated();
    }


    public void UpdateNotes(string? notes)
    {
        Notes = NormalizeOptionalString(notes);

        MarkAsUpdated();
    }


    // ==========================================
    // CALCULATED VALUES
    // ==========================================

    public int GetAgeInDays()
    {
        DateOnly today =
            DateOnly.FromDateTime(DateTime.Today);

        return today.DayNumber - BirthDate.DayNumber;
    }


    public int GetAgeInYears()
    {
        DateOnly today =
            DateOnly.FromDateTime(DateTime.Today);

        int age = today.Year - BirthDate.Year;

        if (BirthDate.AddYears(age) > today)
            age--;

        return age;
    }


    // ==========================================
    // PRIVATE VALIDATION METHODS
    // ==========================================

    private static void ValidateBreed(string breed)
    {
        if (string.IsNullOrWhiteSpace(breed))
            throw new ArgumentException(
                "La razza è obbligatoria.",
                nameof(breed));
    }


    private static void ValidateSex(DogSex sex)
    {
        if (!Enum.IsDefined(sex))
            throw new ArgumentException(
                "Il sesso non è valido.",
                nameof(sex));
    }


    private static void ValidateBirthDate(DateOnly birthDate)
    {
        if (birthDate == default ||
            birthDate > DateOnly.FromDateTime(DateTime.Today))
            throw new ArgumentException(
                "La data di nascita non è valida.",
                nameof(birthDate));
    }


    private static string? NormalizeOptionalString(string? value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? null
            : value.Trim();
    }


    private void MarkAsUpdated()
    {
        UpdatedAt = DateTimeOffset.UtcNow;
    }
    }
