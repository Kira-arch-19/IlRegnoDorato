
using IlRegnoDorato.Domain.Breeding.Entities;
using IlRegnoDorato.Domain.Breeding.Enums;
using IlRegnoDorato.Domain.Dogs.Entities;
using IlRegnoDorato.Domain.Dogs.Enums;

namespace IlRegnoDorato.Domain.Breeding.Services;

public class HeatCycleService
{
    // ==========================================
    // DOG VALIDATION
    // ==========================================

    public void ValidateDog(
        Dog dog,
        DateOnly startDate)
    {
        ArgumentNullException.ThrowIfNull(dog);

        if (dog.Sex != DogSex.Female)
        {
            throw new InvalidOperationException(
                "Il ciclo riproduttivo richiede un cane di sesso femminile.");
        }

        if (startDate <= dog.BirthDate)
        {
            throw new InvalidOperationException(
                "Il ciclo deve essere successivo alla nascita.");
        }

        if (dog.DeathDate.HasValue &&
            startDate > dog.DeathDate.Value)
        {
            throw new InvalidOperationException(
                "Il ciclo non può essere successivo al decesso.");
        }
    }


    // ==========================================
    // CYCLE CREATION
    // ==========================================

    public HeatCycle CreateCycle(
        Dog dog,
        DateOnly startDate,
        IEnumerable<HeatCycle> existingCycles)
    {
        ArgumentNullException.ThrowIfNull(existingCycles);

        ValidateDog(dog, startDate);

        if (dog.LifeStatus != DogLifeStatus.Alive)
        {
            throw new InvalidOperationException(
                "Non è possibile aprire un ciclo attivo per un cane deceduto.");
        }

        var dogCycles = existingCycles
            .Where(x => x.DogId == dog.Id)
            .ToList();

        if (dogCycles.Any(x => x.IsActive))
        {
            throw new InvalidOperationException(
                "Il cane possiede già un ciclo riproduttivo attivo.");
        }

        bool hasOverlappingCycle = dogCycles.Any(x =>
            x.Status != HeatCycleStatus.Cancelled &&
            (!x.EndDate.HasValue ||
             x.EndDate.Value >= startDate));

        if (hasOverlappingCycle)
        {
            throw new InvalidOperationException(
                "Il nuovo ciclo si sovrappone allo storico esistente.");
        }

        return new HeatCycle(
            dog.Id,
            startDate);
    }


    // ==========================================
    // HISTORY
    // ==========================================

    public IReadOnlyCollection<HeatCycle> GetCycleHistory(
        Guid dogId,
        IEnumerable<HeatCycle> cycles)
    {
        ArgumentNullException.ThrowIfNull(cycles);

        if (dogId == Guid.Empty)
        {
            throw new ArgumentException(
                "L'identificativo del cane non è valido.",
                nameof(dogId));
        }

        return cycles
            .Where(x => x.DogId == dogId)
            .OrderByDescending(x => x.StartDate)
            .ToList()
            .AsReadOnly();
    }

    public HeatCycle? GetLatestCycle(
        Guid dogId,
        IEnumerable<HeatCycle> cycles)
    {
        return GetCycleHistory(dogId, cycles)
            .FirstOrDefault(x =>
                x.Status != HeatCycleStatus.Cancelled);
    }


    // ==========================================
    // CYCLE INTERVAL ANALYSIS
    // ==========================================

    public double? GetAverageCycleIntervalInDays(
        Guid dogId,
        IEnumerable<HeatCycle> cycles)
    {
        var validCycles = GetCycleHistory(dogId, cycles)
            .Where(x =>
                x.Status == HeatCycleStatus.Completed)
            .OrderBy(x => x.StartDate)
            .ToList();

        if (validCycles.Count < 2)
        {
            return null;
        }

        var intervals = new List<int>();

        for (int i = 1; i < validCycles.Count; i++)
        {
            int interval =
                validCycles[i].StartDate.DayNumber -
                validCycles[i - 1].StartDate.DayNumber;

            intervals.Add(interval);
        }

        return intervals.Average();
    }
}
