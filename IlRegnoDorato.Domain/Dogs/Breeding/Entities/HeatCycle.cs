
using IlRegnoDorato.Domain.Breeding.Enums;
using IlRegnoDorato.Domain.Breeding.ValueObjects;

namespace IlRegnoDorato.Domain.Breeding.Entities;

public class HeatCycle
{
    // ==========================================
    // IDENTIFICATION
    // ==========================================

    public Guid Id { get; private set; }

    public Guid DogId { get; private set; }


    // ==========================================
    // CYCLE INFORMATION
    // ==========================================

    public DateOnly StartDate { get; private set; }

    public DateOnly? EndDate { get; private set; }

    public HeatPhase CurrentPhase { get; private set; }

    public HeatCycleStatus Status { get; private set; }

    public bool IsActive =>
        Status == HeatCycleStatus.Active;


    // ==========================================
    // CHILD ENTITIES
    // ==========================================

    private readonly List<HeatObservation> _observations
        = new();

    private readonly List<ProgesteroneMeasurement>
        _progesteroneMeasurements = new();

    public IReadOnlyCollection<HeatObservation> Observations
        => _observations.AsReadOnly();

    public IReadOnlyCollection<ProgesteroneMeasurement>
        ProgesteroneMeasurements
        => _progesteroneMeasurements.AsReadOnly();


    // ==========================================
    // ADDITIONAL INFORMATION
    // ==========================================

    public string? CancellationReason { get; private set; }

    public string? Notes { get; private set; }


    // ==========================================
    // AUDIT
    // ==========================================

    public DateTimeOffset CreatedAt { get; private set; }

    public DateTimeOffset? UpdatedAt { get; private set; }


    // ==========================================
    // CONSTRUCTOR
    // ==========================================

    public HeatCycle(
        Guid dogId,
        DateOnly startDate)
    {
        if (dogId == Guid.Empty)
        {
            throw new ArgumentException(
                "L'identificativo del cane non è valido.",
                nameof(dogId));
        }

        ValidateStartDate(startDate);

        Id = Guid.NewGuid();

        DogId = dogId;

        StartDate = startDate;

        CurrentPhase = HeatPhase.Unknown;

        Status = HeatCycleStatus.Active;

        CreatedAt = DateTimeOffset.UtcNow;
    }


    // ==========================================
    // PHASE MANAGEMENT
    // ==========================================

    public void UpdatePhase(HeatPhase phase)
    {
        EnsureActive();

        if (!Enum.IsDefined(phase))
        {
            throw new ArgumentException(
                "La fase del ciclo non è valida.",
                nameof(phase));
        }

        if (CurrentPhase == phase)
        {
            return;
        }

        CurrentPhase = phase;

        MarkAsUpdated();
    }


    // ==========================================
    // OBSERVATIONS
    // ==========================================

    public HeatObservation AddObservation(
        DateOnly observationDate,
        HeatPhase observedPhase,
        string description)
    {
        EnsureActive();

        ValidateEventDate(observationDate);

        var observation = new HeatObservation(
            Id,
            observationDate,
            observedPhase,
            description);

        _observations.Add(observation);

        MarkAsUpdated();

        return observation;
    }


    // ==========================================
    // PROGESTERONE MEASUREMENTS
    // ==========================================

    public ProgesteroneMeasurement AddProgesteroneMeasurement(
        DateTimeOffset measuredAt,
        ProgesteroneLevel level,
        string? laboratory = null,
        string? notes = null)
    {
        EnsureActive();

        DateOnly measurementDate =
            DateOnly.FromDateTime(measuredAt.Date);

        ValidateEventDate(measurementDate);

        var measurement = new ProgesteroneMeasurement(
            Id,
            measuredAt,
            level,
            laboratory,
            notes);

        _progesteroneMeasurements.Add(measurement);

        MarkAsUpdated();

        return measurement;
    }

    public ProgesteroneMeasurement?
        GetLatestProgesteroneMeasurement()
    {
        return _progesteroneMeasurements
            .OrderByDescending(x => x.MeasuredAt)
            .FirstOrDefault();
    }

    public IReadOnlyCollection<ProgesteroneMeasurement>
        GetProgesteroneHistory()
    {
        return _progesteroneMeasurements
            .OrderBy(x => x.MeasuredAt)
            .ToList()
            .AsReadOnly();
    }


    // ==========================================
    // CYCLE LIFECYCLE
    // ==========================================

    public void Complete(DateOnly endDate)
    {
        EnsureActive();

        ValidateEndDate(endDate);

        EndDate = endDate;

        Status = HeatCycleStatus.Completed;

        MarkAsUpdated();
    }

    public void Cancel(
        DateOnly cancellationDate,
        string reason)
    {
        EnsureActive();

        ValidateEndDate(cancellationDate);

        if (string.IsNullOrWhiteSpace(reason))
        {
            throw new ArgumentException(
                "Il motivo dell'annullamento è obbligatorio.",
                nameof(reason));
        }

        EndDate = cancellationDate;

        CancellationReason = reason.Trim();

        Status = HeatCycleStatus.Cancelled;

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

    public bool ContainsDate(DateOnly date)
    {
        if (Status == HeatCycleStatus.Cancelled)
        {
            return false;
        }

        DateOnly lastDate = EndDate ??
            DateOnly.FromDateTime(DateTime.Today);

        return date >= StartDate &&
               date <= lastDate;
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
    // VALIDATION
    // ==========================================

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

    private void ValidateEventDate(DateOnly date)
    {
        DateOnly today =
            DateOnly.FromDateTime(DateTime.Today);

        if (date < StartDate || date > today)
        {
            throw new ArgumentException(
                "La data non appartiene al periodo del ciclo.",
                nameof(date));
        }
    }

    private void ValidateEndDate(DateOnly endDate)
    {
        ValidateEventDate(endDate);

        bool hasLaterObservations = _observations
            .Any(x => x.ObservationDate > endDate);

        bool hasLaterMeasurements = _progesteroneMeasurements
            .Any(x =>
                DateOnly.FromDateTime(x.MeasuredAt.Date)
                > endDate);

        if (hasLaterObservations || hasLaterMeasurements)
        {
            throw new InvalidOperationException(
                "Il ciclo contiene registrazioni successive alla data di fine.");
        }
    }

    private void EnsureActive()
    {
        if (!IsActive)
        {
            throw new InvalidOperationException(
                "Il ciclo riproduttivo non risulta attivo.");
        }
    }

    private void MarkAsUpdated()
    {
        UpdatedAt = DateTimeOffset.UtcNow;
    }
}
