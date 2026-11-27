
using IlRegnoDorato.Domain.Dogs.Enums;

namespace IlRegnoDorato.Domain.Dogs.Entities;

public class DogOwnership
{
    // ==========================================
    // IDENTIFICATION
    // ==========================================

    public Guid Id { get; private set; }

    public Guid DogId { get; private set; }

    public Guid? CustomerId { get; private set; }


    // ==========================================
    // OWNERSHIP INFORMATION
    // ==========================================

    public DogOwnershipType OwnershipType
    {
        get;
        private set;
    }

    public OwnershipStartReason StartReason
    {
        get;
        private set;
    }

    public OwnershipEndReason? EndReason
    {
        get;
        private set;
    }


    // ==========================================
    // OWNERSHIP PERIOD
    // ==========================================

    public DateOnly StartDate { get; private set; }

    public DateOnly? EndDate { get; private set; }

    public bool IsActive => EndDate is null;


    // ==========================================
    // ADDITIONAL INFORMATION
    // ==========================================

    public string? Notes { get; private set; }


    // ==========================================
    // AUDIT
    // ==========================================

    public DateTimeOffset CreatedAt { get; private set; }

    public DateTimeOffset? UpdatedAt { get; private set; }


    // ==========================================
    // CONSTRUCTOR
    // ==========================================

    public DogOwnership(
        Guid dogId,
        Guid? customerId,
        DogOwnershipType ownershipType,
        DateOnly startDate,
        OwnershipStartReason startReason)
    {
        ValidateDogId(dogId);

        ValidateOwnershipType(ownershipType);

        ValidateCustomerId(customerId, ownershipType);

        ValidateStartDate(startDate);

        ValidateStartReason(startReason);

        Id = Guid.NewGuid();

        DogId = dogId;
        CustomerId = customerId;
        OwnershipType = ownershipType;
        StartDate = startDate;
        StartReason = startReason;

        CreatedAt = DateTimeOffset.UtcNow;
    }


    // ==========================================
    // OWNERSHIP METHODS
    // ==========================================

    public void EndOwnership(
        DateOnly endDate,
        OwnershipEndReason endReason)
    {
        EnsureActive();

        ValidateEndDate(endDate);

        ValidateEndReason(endReason);

        EndDate = endDate;
        EndReason = endReason;

        MarkAsUpdated();
    }


    // ==========================================
    // NOTES
    // ==========================================

    public void UpdateNotes(string? notes)
    {
        Notes = string.IsNullOrWhiteSpace(notes)
            ? null
            : notes.Trim();

        MarkAsUpdated();
    }


    // ==========================================
    // CALCULATED VALUES
    // ==========================================

    public int GetDurationInDays()
    {
        DateOnly referenceDate = EndDate ??
            DateOnly.FromDateTime(DateTime.Today);

        return referenceDate.DayNumber -
               StartDate.DayNumber;
    }

    public bool WasActiveOn(DateOnly date)
    {
        return date >= StartDate &&
               (!EndDate.HasValue ||
                date < EndDate.Value);
    }

    public bool BelongsToCustomer(Guid customerId)
    {
        return OwnershipType == DogOwnershipType.Customer &&
               CustomerId == customerId;
    }


    // ==========================================
    // VALIDATION METHODS
    // ==========================================

    private static void ValidateDogId(Guid dogId)
    {
        if (dogId == Guid.Empty)
        {
            throw new ArgumentException(
                "L'identificativo del cane non è valido.",
                nameof(dogId));
        }
    }

    private static void ValidateOwnershipType(
        DogOwnershipType ownershipType)
    {
        if (!Enum.IsDefined(ownershipType) ||
            ownershipType == DogOwnershipType.Unknown)
        {
            throw new ArgumentException(
                "Il tipo di proprietà non è valido.",
                nameof(ownershipType));
        }
    }

    private static void ValidateCustomerId(
        Guid? customerId,
        DogOwnershipType ownershipType)
    {
        if (ownershipType == DogOwnershipType.Customer)
        {
            if (!customerId.HasValue ||
                customerId.Value == Guid.Empty)
            {
                throw new ArgumentException(
                    "La proprietà richiede un cliente valido.",
                    nameof(customerId));
            }
        }
        else if (customerId.HasValue)
        {
            throw new ArgumentException(
                "Il cliente non è previsto per questo tipo di proprietà.",
                nameof(customerId));
        }
    }

    private static void ValidateStartDate(
        DateOnly startDate)
    {
        DateOnly today =
            DateOnly.FromDateTime(DateTime.Today);

        if (startDate == default || startDate > today)
        {
            throw new ArgumentException(
                "La data di inizio non è valida.",
                nameof(startDate));
        }
    }

    private static void ValidateStartReason(
        OwnershipStartReason startReason)
    {
        if (!Enum.IsDefined(startReason))
        {
            throw new ArgumentException(
                "Il motivo di inizio non è valido.",
                nameof(startReason));
        }
    }

    private void ValidateEndDate(DateOnly endDate)
    {
        DateOnly today =
            DateOnly.FromDateTime(DateTime.Today);

        if (endDate < StartDate || endDate > today)
        {
            throw new ArgumentException(
                "La data di fine non è valida.",
                nameof(endDate));
        }
    }

    private static void ValidateEndReason(
        OwnershipEndReason endReason)
    {
        if (!Enum.IsDefined(endReason))
        {
            throw new ArgumentException(
                "Il motivo di conclusione non è valido.",
                nameof(endReason));
        }
    }

    private void EnsureActive()
    {
        if (!IsActive)
        {
            throw new InvalidOperationException(
                "La proprietà risulta già conclusa.");
        }
    }

    private void MarkAsUpdated()
    {
        UpdatedAt = DateTimeOffset.UtcNow;
    }
}
