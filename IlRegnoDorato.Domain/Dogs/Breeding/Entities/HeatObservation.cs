
using IlRegnoDorato.Domain.Breeding.Enums;

namespace IlRegnoDorato.Domain.Breeding.Entities;

public class HeatObservation
{
    public Guid Id { get; private set; }

    public Guid HeatCycleId { get; private set; }

    public DateOnly ObservationDate { get; private set; }

    public HeatPhase ObservedPhase { get; private set; }

    public string Description { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }


    // ==========================================
    // CONSTRUCTOR
    // ==========================================

    internal HeatObservation(
        Guid heatCycleId,
        DateOnly observationDate,
        HeatPhase observedPhase,
        string description)
    {
        if (heatCycleId == Guid.Empty)
        {
            throw new ArgumentException(
                "L'identificativo del ciclo non è valido.",
                nameof(heatCycleId));
        }

        DateOnly today =
            DateOnly.FromDateTime(DateTime.Today);

        if (observationDate == default ||
            observationDate > today)
        {
            throw new ArgumentException(
                "La data di osservazione non è valida.",
                nameof(observationDate));
        }

        if (!Enum.IsDefined(observedPhase))
        {
            throw new ArgumentException(
                "La fase osservata non è valida.",
                nameof(observedPhase));
        }

        if (string.IsNullOrWhiteSpace(description))
        {
            throw new ArgumentException(
                "La descrizione è obbligatoria.",
                nameof(description));
        }

        if (description.Trim().Length > 2000)
        {
            throw new ArgumentException(
                "La descrizione non può superare 2000 caratteri.",
                nameof(description));
        }

        Id = Guid.NewGuid();

        HeatCycleId = heatCycleId;

        ObservationDate = observationDate;

        ObservedPhase = observedPhase;

        Description = description.Trim();

        CreatedAt = DateTimeOffset.UtcNow;
    }
}
