
using IlRegnoDorato.Domain.Breeding.ValueObjects;

namespace IlRegnoDorato.Domain.Breeding.Entities;

public class ProgesteroneMeasurement
{
    public Guid Id { get; private set; }

    public Guid HeatCycleId { get; private set; }

    public DateTimeOffset MeasuredAt { get; private set; }

    public ProgesteroneLevel Level { get; private set; }

    public string? Laboratory { get; private set; }

    public string? Notes { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }


    // ==========================================
    // CONSTRUCTOR
    // ==========================================

    internal ProgesteroneMeasurement(
        Guid heatCycleId,
        DateTimeOffset measuredAt,
        ProgesteroneLevel level,
        string? laboratory,
        string? notes)
    {
        if (heatCycleId == Guid.Empty)
        {
            throw new ArgumentException(
                "L'identificativo del ciclo non è valido.",
                nameof(heatCycleId));
        }

        if (measuredAt == default ||
            measuredAt > DateTimeOffset.UtcNow)
        {
            throw new ArgumentException(
                "La data della misurazione non è valida.",
                nameof(measuredAt));
        }

        ArgumentNullException.ThrowIfNull(level);

        Id = Guid.NewGuid();

        HeatCycleId = heatCycleId;

        MeasuredAt = measuredAt;

        Level = level;

        Laboratory = NormalizeOptional(laboratory);

        Notes = NormalizeOptional(notes);

        CreatedAt = DateTimeOffset.UtcNow;
    }

    private static string? NormalizeOptional(string? value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? null
            : value.Trim();
    }
}
