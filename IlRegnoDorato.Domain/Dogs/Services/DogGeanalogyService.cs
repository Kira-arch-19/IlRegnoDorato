
using IlRegnoDorato.Domain.Dogs.Entities;
using IlRegnoDorato.Domain.Dogs.Enums;

namespace IlRegnoDorato.Domain.Dogs.Services;

public class DogGenealogyService
{
    // ==========================================
    // PARENT VALIDATION
    // ==========================================

    public void ValidateFather(Dog child, Dog father)
    {
        ValidateParent(child, father);

        if (father.Sex != DogSex.Male)
        {
            throw new InvalidOperationException(
                "Il padre deve essere di sesso maschile.");
        }
    }

    public void ValidateMother(Dog child, Dog mother)
    {
        ValidateParent(child, mother);

        if (mother.Sex != DogSex.Female)
        {
            throw new InvalidOperationException(
                "La madre deve essere di sesso femminile.");
        }
    }

    private static void ValidateParent(
        Dog child,
        Dog parent)
    {
        ArgumentNullException.ThrowIfNull(child);
        ArgumentNullException.ThrowIfNull(parent);

        if (child.Id == parent.Id)
        {
            throw new InvalidOperationException(
                "Un cane non può essere genitore di sé stesso.");
        }

        if (parent.BirthDate >= child.BirthDate)
        {
            throw new InvalidOperationException(
                "Il genitore deve essere nato prima del figlio.");
        }
    }


    // ==========================================
    // CYCLE DETECTION
    // ==========================================

    public bool WouldCreateCycle(
        Guid dogId,
        Guid proposedParentId,
        IReadOnlyDictionary<Guid, DogGenealogy> genealogies)
    {
        ArgumentNullException.ThrowIfNull(genealogies);

        if (dogId == Guid.Empty ||
            proposedParentId == Guid.Empty)
        {
            throw new ArgumentException(
                "Gli identificativi devono essere validi.");
        }

        if (dogId == proposedParentId)
        {
            return true;
        }

        var visited = new HashSet<Guid>();

        var pending = new Stack<Guid>();

        pending.Push(proposedParentId);

        while (pending.Count > 0)
        {
            Guid currentId = pending.Pop();

            if (currentId == dogId)
            {
                return true;
            }

            if (!visited.Add(currentId))
            {
                continue;
            }

            if (!genealogies.TryGetValue(
                currentId,
                out var genealogy))
            {
                continue;
            }

            foreach (Guid parentId in genealogy.GetParentIds())
            {
                pending.Push(parentId);
            }
        }

        return false;
    }


    // ==========================================
    // ANCESTOR DISCOVERY
    // ==========================================

    public IReadOnlyCollection<Guid> GetAncestors(
        Guid dogId,
        IReadOnlyDictionary<Guid, DogGenealogy> genealogies,
        int maxGenerations = 5)
    {
        ArgumentNullException.ThrowIfNull(genealogies);

        if (dogId == Guid.Empty)
        {
            throw new ArgumentException(
                "L'identificativo del cane non è valido.",
                nameof(dogId));
        }

        if (maxGenerations < 1)
        {
            throw new ArgumentOutOfRangeException(
                nameof(maxGenerations));
        }

        var ancestors = new HashSet<Guid>();

        var visited = new HashSet<Guid> { dogId };

        var pending =
            new Queue<(Guid DogId, int Generation)>();

        pending.Enqueue((dogId, 0));

        while (pending.Count > 0)
        {
            var current = pending.Dequeue();

            if (current.Generation >= maxGenerations)
            {
                continue;
            }

            if (!genealogies.TryGetValue(
                current.DogId,
                out var genealogy))
            {
                continue;
            }

            foreach (Guid parentId in genealogy.GetParentIds())
            {
                if (!visited.Add(parentId))
                {
                    continue;
                }

                ancestors.Add(parentId);

                pending.Enqueue((
                    parentId,
                    current.Generation + 1));
            }
        }

        return ancestors.ToList().AsReadOnly();
    }


    // ==========================================
    // COMMON ANCESTORS
    // ==========================================

    public IReadOnlyCollection<Guid> GetCommonAncestors(
        Guid firstDogId,
        Guid secondDogId,
        IReadOnlyDictionary<Guid, DogGenealogy> genealogies,
        int maxGenerations = 5)
    {
        var firstAncestors = GetAncestors(
            firstDogId,
            genealogies,
            maxGenerations);

        var secondAncestors = GetAncestors(
            secondDogId,
            genealogies,
            maxGenerations);

        return firstAncestors
            .Intersect(secondAncestors)
            .ToList()
            .AsReadOnly();
    }
}
