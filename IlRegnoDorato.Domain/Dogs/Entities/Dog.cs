
using System;
using System.Linq;
using IlRegnoDorato.Domain.Dogs.Enums;

namespace IlRegnoDorato.Domain.Dogs.Entities;

public class Dog
{
    // ==========================================
    // IDENTIFICATION
    // ==========================================

    public Guid Id { get; private set; }
    public Guid? FatherId { get; private set; }

    public Guid? MotherId { get; private set; }
    public string? Name { get; private set; }

    public string Breed { get; private set; }

    public DogSex Sex { get; private set; }

    public DateOnly BirthDate { get; private set; }

    public string? Microchip { get; private set; }


    // ==========================================
    // PEDIGREE
    // ==========================================

    public string? PedigreeName { get; private set; }

    public string? PedigreeNumber { get; private set; }


    // ==========================================
    // PHYSICAL CHARACTERISTICS
    // ==========================================

    public string? CoatColor { get; private set; }

    public string? CollarColor { get; private set; }


    // ==========================================
    // STATUS
    // ==========================================

    public DogLifeStatus LifeStatus { get; private set; }

    public DogCommercialStatus CommercialStatus { get; private set; }

    public DogBreedingStatus BreedingStatus { get; private set; }

    public DogOwnershipType OwnershipType { get; private set; }

    public DateOnly? DeathDate { get; private set; }


    // ==========================================
    // NOTES AND AUDIT
    // ==========================================

    public string? Notes { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    public DateTimeOffset? UpdatedAt { get; private set; }


    // ==========================================
    // CONSTRUCTOR
    // ==========================================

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
    // PERSONAL INFORMATION METHODS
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


    public void UpdateBreed(string breed)
    {
        ValidateBreed(breed);

        Breed = breed.Trim();

        MarkAsUpdated();
    }


    public void UpdateSex(DogSex sex)
    {
        ValidateSex(sex);

        if (BreedingStatus == DogBreedingStatus.Active &&
            sex == DogSex.Unknown)
        {
            throw new InvalidOperationException(
                "Un riproduttore attivo deve avere un sesso definito.");
        }

        Sex = sex;

        MarkAsUpdated();
    }


    public void UpdateBirthDate(DateOnly birthDate)
    {
        ValidateBirthDate(birthDate);

        if (DeathDate.HasValue &&
            birthDate > DeathDate.Value)
        {
            throw new ArgumentException(
                "La nascita non può essere successiva al decesso.",
                nameof(birthDate));
        }

        BirthDate = birthDate;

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
        {
            throw new ArgumentException(
                "Il microchip deve contenere esattamente 15 cifre.",
                nameof(microchip));
        }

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
    // COMMERCIAL METHODS
    // ==========================================

    public void MarkAsAvailable()
    {
        EnsureAlive();

        if (OwnershipType != DogOwnershipType.Kennel)
        {
            throw new InvalidOperationException(
                "Il cane deve appartenere all'allevamento.");
        }

        if (CommercialStatus != DogCommercialStatus.NotForSale)
        {
            throw new InvalidOperationException(
                "Lo stato commerciale non consente la vendita.");
        }

        CommercialStatus = DogCommercialStatus.Available;

        MarkAsUpdated();
    }


    public void Reserve()
    {
        EnsureAlive();

        if (CommercialStatus != DogCommercialStatus.Available)
        {
            throw new InvalidOperationException(
                "Il cane non è disponibile per la prenotazione.");
        }

        CommercialStatus = DogCommercialStatus.Reserved;

        MarkAsUpdated();
    }


    public void CancelReservation()
    {
        EnsureAlive();

        if (CommercialStatus != DogCommercialStatus.Reserved)
        {
            throw new InvalidOperationException(
                "Il cane non risulta prenotato.");
        }

        CommercialStatus = DogCommercialStatus.Available;

        MarkAsUpdated();
    }


    public void MarkAsSold()
    {
        EnsureAlive();

        if (CommercialStatus != DogCommercialStatus.Reserved)
        {
            throw new InvalidOperationException(
                "Il cane deve essere prima prenotato.");
        }

        CommercialStatus = DogCommercialStatus.Sold;
        OwnershipType = DogOwnershipType.Customer;

        RetireBreedingIfNecessary();

        MarkAsUpdated();
    }


    public void WithdrawFromSale()
    {
        EnsureAlive();

        if (CommercialStatus != DogCommercialStatus.Available)
        {
            throw new InvalidOperationException(
                "Il cane non può essere ritirato dalla vendita.");
        }

        CommercialStatus = DogCommercialStatus.NotForSale;

        MarkAsUpdated();
    }


    // ==========================================
    // BREEDING METHODS
    // ==========================================

    public void MarkAsBreedingCandidate()
    {
        EnsureAlive();

        if (BreedingStatus != DogBreedingStatus.NotEvaluated)
        {
            throw new InvalidOperationException(
                "Il cane è già stato valutato.");
        }

        BreedingStatus = DogBreedingStatus.Candidate;

        MarkAsUpdated();
    }


    public void ActivateBreeding()
    {
        EnsureAlive();

        if (BreedingStatus != DogBreedingStatus.Candidate)
        {
            throw new InvalidOperationException(
                "Il cane non è candidato alla riproduzione.");
        }

        if (Sex == DogSex.Unknown)
        {
            throw new InvalidOperationException(
                "Il sesso del cane deve essere definito.");
        }

        BreedingStatus = DogBreedingStatus.Active;

        MarkAsUpdated();
    }


    public void RetireFromBreeding()
    {
        EnsureAlive();

        if (BreedingStatus != DogBreedingStatus.Active &&
            BreedingStatus != DogBreedingStatus.Candidate)
        {
            throw new InvalidOperationException(
                "Il cane non è attivo o candidato alla riproduzione.");
        }

        BreedingStatus = DogBreedingStatus.Retired;

        MarkAsUpdated();
    }


    public void MarkAsNotEligibleForBreeding()
    {
        EnsureAlive();

        if (BreedingStatus == DogBreedingStatus.Retired ||
            BreedingStatus == DogBreedingStatus.NotEligible)
        {
            throw new InvalidOperationException(
                "Lo stato riproduttivo non consente questa operazione.");
        }

        BreedingStatus = DogBreedingStatus.NotEligible;

        MarkAsUpdated();
    }


    // ==========================================
    // OWNERSHIP METHODS
    // ==========================================

    public void AssignOwnershipType(
        DogOwnershipType ownershipType)
    {
        EnsureAlive();

        if (!Enum.IsDefined(ownershipType))
        {
            throw new ArgumentException(
                "Tipologia di proprietà non valida.",
                nameof(ownershipType));
        }

        if (CommercialStatus == DogCommercialStatus.Available ||
            CommercialStatus == DogCommercialStatus.Reserved ||
            CommercialStatus == DogCommercialStatus.Sold)
        {
            throw new InvalidOperationException(
                "Non è possibile modificare direttamente la proprietà.");
        }

        OwnershipType = ownershipType;

        MarkAsUpdated();
    }


    // ==========================================
    // LIFE STATUS METHODS
    // ==========================================

    public void MarkAsDeceased(DateOnly deathDate)
    {
        EnsureAlive();

        DateOnly today =
            DateOnly.FromDateTime(DateTime.Today);

        if (deathDate < BirthDate ||
            deathDate > today)
        {
            throw new ArgumentException(
                "La data del decesso non è valida.",
                nameof(deathDate));
        }

        DeathDate = deathDate;
        LifeStatus = DogLifeStatus.Deceased;

        if (CommercialStatus != DogCommercialStatus.Sold)
        {
            CommercialStatus = DogCommercialStatus.NotForSale;
        }

        RetireBreedingIfNecessary();

        MarkAsUpdated();
    }


    // ==========================================
    // CALCULATED VALUES
    // ==========================================

    public int GetAgeInDays()
    {
        DateOnly referenceDate = DeathDate ??
            DateOnly.FromDateTime(DateTime.Today);

        return referenceDate.DayNumber -
            BirthDate.DayNumber;
    }


    public int GetAgeInYears()
    {
        DateOnly referenceDate = DeathDate ??
            DateOnly.FromDateTime(DateTime.Today);

        int age = referenceDate.Year - BirthDate.Year;

        if (BirthDate.AddYears(age) > referenceDate)
        {
            age--;
        }

        return age;
    }


    // ==========================================
    // PRIVATE VALIDATION METHODS
    // ==========================================

    private static void ValidateBreed(string breed)
    {
        if (string.IsNullOrWhiteSpace(breed))
        {
            throw new ArgumentException(
                "La razza è obbligatoria.",
                nameof(breed));
        }
    }


    private static void ValidateSex(DogSex sex)
    {
        if (!Enum.IsDefined(sex))
        {
            throw new ArgumentException(
                "Il sesso non è valido.",
                nameof(sex));
        }
    }


    private static void ValidateBirthDate(DateOnly birthDate)
    {
        DateOnly today =
            DateOnly.FromDateTime(DateTime.Today);

        if (birthDate == default || birthDate > today)
        {
            throw new ArgumentException(
                "La data di nascita non è valida.",
                nameof(birthDate));
        }
    }


    private void EnsureAlive()
    {
        if (LifeStatus == DogLifeStatus.Deceased)
        {
            throw new InvalidOperationException(
                "L'operazione non è consentita su un cane deceduto.");
        }
    }


    // ==========================================
    // PRIVATE HELPER METHODS
    // ==========================================

    private static string? NormalizeOptionalString(
        string? value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? null
            : value.Trim();
    }


    private void RetireBreedingIfNecessary()
    {
        if (BreedingStatus == DogBreedingStatus.Active ||
            BreedingStatus == DogBreedingStatus.Candidate)
        {
            BreedingStatus = DogBreedingStatus.Retired;
        }
    }


    private void MarkAsUpdated()
    {
        UpdatedAt = DateTimeOffset.UtcNow;
    }
}
