
using IlRegnoDorato.Domain.Dogs.Enums;

namespace IlRegnoDorato.Domain.Dogs.Entities;

public class DogGenealogy
{
    // ==========================================
    // IDENTIFICATION
    // ==========================================

    public Guid Id { get; private set; }

    public Guid DogId { get; private set; }


    // ==========================================
    // PARENTS
    // ==========================================

    public Guid? FatherId { get; private set; }

    public Guid? MotherId { get; private set; }

    public bool HasFather => FatherId.HasValue;

    public bool HasMother => MotherId.HasValue;

    public bool HasBothParents =>
        HasFather && HasMother;


    // ==========================================
    // VERIFICATION
    // ==========================================

    public GenealogySource Source { get; private set; }

    public bool IsVerified { get; private set; }

    public DateTimeOffset? VerifiedAt { get; private set; }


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

    public DogGenealogy(Guid dogId)
    {
        if (dogId == Guid.Empty)
        {
            throw new ArgumentException(
                "L'identificativo del cane non è valido.",
                nameof(dogId));
        }

        Id = Guid.NewGuid();

        DogId = dogId;

        Source = GenealogySource.Unknown;

        IsVerified = false;

        CreatedAt = DateTimeOffset.UtcNow;
    }


    // ==========================================
    // PARENT MANAGEMENT
    // ==========================================

    public void AssignFather(Guid fatherId)
    {
        AssignParents(fatherId, MotherId);
    }

    public void AssignMother(Guid motherId)
    {
        AssignParents(FatherId, motherId);
    }

    public void AssignParents(
        Guid? fatherId,
        Guid? motherId)
    {
        ValidateParentId(fatherId);
        ValidateParentId(motherId);

        if (fatherId.HasValue &&
            motherId.HasValue &&
            fatherId == motherId)
        {
            throw new ArgumentException(
                "Il padre e la madre non possono essere lo stesso cane.");
        }

        if (FatherId == fatherId &&
            MotherId == motherId)
        {
            return;
        }

        FatherId = fatherId;
        MotherId = motherId;

        InvalidateVerification();

        MarkAsUpdated();
    }

    public void RemoveFather()
    {
        AssignParents(null, MotherId);
    }

    public void RemoveMother()
    {
        AssignParents(FatherId, null);
    }

    public void RemoveParents()
    {
        AssignParents(null, null);
    }


    // ==========================================
    // SOURCE MANAGEMENT
    // ==========================================

    public void UpdateSource(GenealogySource source)
    {
        if (!Enum.IsDefined(source))
        {
            throw new ArgumentException(
                "La provenienza genealogica non è valida.",
                nameof(source));
        }

        if (Source == source)
        {
            return;
        }

        Source = source;

        InvalidateVerification();

        MarkAsUpdated();
    }


    // ==========================================
    // VERIFICATION MANAGEMENT
    // ==========================================

    public void Verify()
    {
        if (!HasBothParents)
        {
            throw new InvalidOperationException(
                "Entrambi i genitori devono essere presenti.");
        }

        if (Source == GenealogySource.Unknown)
        {
            throw new InvalidOperationException(
                "La provenienza genealogica deve essere conosciuta.");
        }

        if (IsVerified)
        {
            return;
        }

        IsVerified = true;

        VerifiedAt = DateTimeOffset.UtcNow;

        MarkAsUpdated();
    }

    public void RevokeVerification()
    {
        if (!IsVerified)
        {
            return;
        }

        InvalidateVerification();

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
    // QUERY METHODS
    // ==========================================

    public bool HasParent(Guid parentId)
    {
        if (parentId == Guid.Empty)
        {
            return false;
        }

        return FatherId == parentId ||
               MotherId == parentId;
    }

    public IReadOnlyCollection<Guid> GetParentIds()
    {
        var parents = new List<Guid>();

        if (FatherId.HasValue)
        {
            parents.Add(FatherId.Value);
        }

        if (MotherId.HasValue)
        {
            parents.Add(MotherId.Value);
        }

        return parents.AsReadOnly();
    }


    // ==========================================
    // PRIVATE METHODS
    // ==========================================

    private void ValidateParentId(Guid? parentId)
    {
        if (!parentId.HasValue)
        {
            return;
        }

        if (parentId.Value == Guid.Empty)
        {
            throw new ArgumentException(
                "L'identificativo del genitore non è valido.",
                nameof(parentId));
        }

        if (parentId.Value == DogId)
        {
            throw new ArgumentException(
                "Un cane non può essere genitore di sé stesso.",
                nameof(parentId));
        }
    }

    private void InvalidateVerification()
    {
        IsVerified = false;

        VerifiedAt = null;
    }

    private void MarkAsUpdated()
    {
        UpdatedAt = DateTimeOffset.UtcNow;
    }
}
