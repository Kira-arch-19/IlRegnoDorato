
using IlRegnoDorato.Domain.Breeding.Entities;
using IlRegnoDorato.Domain.Breeding.Enums;
using IlRegnoDorato.Domain.Breeding.ValueObjects;

namespace IlRegnoDorato.Tests.Tests.Breeding;

public class HeatCycleTests
{
    // ==========================================
    // HELPERS
    // ==========================================

    private static readonly DateOnly StartDate =
        new DateOnly(2024, 1, 1);

    private static HeatCycle CreateCycle()
    {
        return new HeatCycle(
            Guid.NewGuid(),
            StartDate);
    }

    private static ProgesteroneLevel CreateLevel(
        decimal value = 5m)
    {
        return new ProgesteroneLevel(
            value,
            ProgesteroneUnit.NanogramsPerMilliliter);
    }

    private static DateTimeOffset CreateMeasurementDate(
        int daysAfterStart,
        int hour = 10)
    {
        return new DateTimeOffset(
            2024, 1, 1,
            hour, 0, 0,
            TimeSpan.Zero)
            .AddDays(daysAfterStart);
    }


    // ==========================================
    // CONSTRUCTOR TESTS
    // ==========================================

    [Fact]
    public void Constructor_ShouldInitializeCycle()
    {
        var dogId = Guid.NewGuid();

        var cycle = new HeatCycle(dogId, StartDate);

        Assert.NotEqual(Guid.Empty, cycle.Id);
        Assert.Equal(dogId, cycle.DogId);
        Assert.Equal(StartDate, cycle.StartDate);

        Assert.Null(cycle.EndDate);

        Assert.Equal(
            HeatPhase.Unknown,
            cycle.CurrentPhase);

        Assert.Equal(
            HeatCycleStatus.Active,
            cycle.Status);

        Assert.True(cycle.IsActive);
        Assert.Empty(cycle.Observations);
        Assert.Empty(cycle.ProgesteroneMeasurements);

        Assert.Null(cycle.CancellationReason);
        Assert.Null(cycle.Notes);
        Assert.Null(cycle.UpdatedAt);
        Assert.NotEqual(default, cycle.CreatedAt);
    }

    [Fact]
    public void Constructor_ShouldGenerateUniqueIds()
    {
        Assert.NotEqual(
            CreateCycle().Id,
            CreateCycle().Id);
    }

    [Fact]
    public void Constructor_ShouldRejectEmptyDogId()
    {
        Assert.Throws<ArgumentException>(() =>
            new HeatCycle(Guid.Empty, StartDate));
    }

    [Fact]
    public void Constructor_ShouldRejectDefaultDate()
    {
        Assert.Throws<ArgumentException>(() =>
            new HeatCycle(Guid.NewGuid(), default));
    }

    [Fact]
    public void Constructor_ShouldRejectFutureDate()
    {
        var futureDate =
            DateOnly.FromDateTime(DateTime.Today)
                .AddDays(1);

        Assert.Throws<ArgumentException>(() =>
            new HeatCycle(
                Guid.NewGuid(),
                futureDate));
    }

    [Fact]
    public void Constructor_ShouldAcceptToday()
    {
        var today =
            DateOnly.FromDateTime(DateTime.Today);

        var cycle = new HeatCycle(
            Guid.NewGuid(),
            today);

        Assert.Equal(today, cycle.StartDate);
    }


    // ==========================================
    // PHASE TESTS
    // ==========================================

    [Theory]
    [InlineData(HeatPhase.Unknown)]
    [InlineData(HeatPhase.Proestrus)]
    [InlineData(HeatPhase.Estrus)]
    [InlineData(HeatPhase.Diestrus)]
    [InlineData(HeatPhase.Anestrus)]
    public void UpdatePhase_ShouldAcceptDefinedPhase(
        HeatPhase phase)
    {
        var cycle = CreateCycle();

        cycle.UpdatePhase(phase);

        Assert.Equal(phase, cycle.CurrentPhase);
    }

    [Theory]
    [InlineData((HeatPhase)(-1))]
    [InlineData((HeatPhase)999)]
    public void UpdatePhase_ShouldRejectInvalidPhase(
        HeatPhase phase)
    {
        var cycle = CreateCycle();

        Assert.Throws<ArgumentException>(() =>
            cycle.UpdatePhase(phase));
    }

    [Fact]
    public void UpdatePhase_ShouldAllowCorrection()
    {
        var cycle = CreateCycle();

        cycle.UpdatePhase(HeatPhase.Estrus);
        cycle.UpdatePhase(HeatPhase.Proestrus);

        Assert.Equal(
            HeatPhase.Proestrus,
            cycle.CurrentPhase);
    }

    [Fact]
    public void UpdatePhase_ShouldBeIdempotent()
    {
        var cycle = CreateCycle();

        cycle.UpdatePhase(HeatPhase.Estrus);

        var updatedAt = cycle.UpdatedAt;

        cycle.UpdatePhase(HeatPhase.Estrus);

        Assert.Equal(updatedAt, cycle.UpdatedAt);
    }


    // ==========================================
    // OBSERVATION TESTS
    // ==========================================

    [Fact]
    public void AddObservation_ShouldCreateChildEntity()
    {
        var cycle = CreateCycle();

        var observation = cycle.AddObservation(
            StartDate.AddDays(1),
            HeatPhase.Proestrus,
            "  Initial observation  ");

        Assert.NotEqual(Guid.Empty, observation.Id);

        Assert.Equal(
            cycle.Id,
            observation.HeatCycleId);

        Assert.Equal(
            StartDate.AddDays(1),
            observation.ObservationDate);

        Assert.Equal(
            HeatPhase.Proestrus,
            observation.ObservedPhase);

        Assert.Equal(
            "Initial observation",
            observation.Description);

        Assert.NotEqual(
            default,
            observation.CreatedAt);

        Assert.Single(cycle.Observations);

        Assert.Contains(
            observation,
            cycle.Observations);

        Assert.NotNull(cycle.UpdatedAt);
    }

    [Fact]
    public void AddObservation_ShouldAllowMultipleObservations()
    {
        var cycle = CreateCycle();

        var first = cycle.AddObservation(
            StartDate,
            HeatPhase.Proestrus,
            "First observation");

        var second = cycle.AddObservation(
            StartDate.AddDays(1),
            HeatPhase.Estrus,
            "Second observation");

        Assert.Equal(2, cycle.Observations.Count);

        Assert.NotEqual(first.Id, second.Id);
    }

    [Fact]
    public void AddObservation_ShouldAllowSameDayObservations()
    {
        var cycle = CreateCycle();

        cycle.AddObservation(
            StartDate,
            HeatPhase.Proestrus,
            "Morning observation");

        cycle.AddObservation(
            StartDate,
            HeatPhase.Proestrus,
            "Evening observation");

        Assert.Equal(2, cycle.Observations.Count);
    }

    [Fact]
    public void AddObservation_ShouldNotChangeCurrentPhase()
    {
        var cycle = CreateCycle();

        cycle.UpdatePhase(HeatPhase.Estrus);

        cycle.AddObservation(
            StartDate,
            HeatPhase.Proestrus,
            "Historical observation");

        Assert.Equal(
            HeatPhase.Estrus,
            cycle.CurrentPhase);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void AddObservation_ShouldRejectEmptyDescription(
        string? description)
    {
        var cycle = CreateCycle();

        Assert.Throws<ArgumentException>(() =>
            cycle.AddObservation(
                StartDate,
                HeatPhase.Proestrus,
                description!));

        Assert.Empty(cycle.Observations);
    }

    [Fact]
    public void AddObservation_ShouldRejectLongDescription()
    {
        var cycle = CreateCycle();

        Assert.Throws<ArgumentException>(() =>
            cycle.AddObservation(
                StartDate,
                HeatPhase.Proestrus,
                new string('A', 2001)));
    }

    [Fact]
    public void AddObservation_ShouldAcceptMaximumLength()
    {
        var cycle = CreateCycle();

        var observation = cycle.AddObservation(
            StartDate,
            HeatPhase.Proestrus,
            new string('A', 2000));

        Assert.Equal(
            2000,
            observation.Description.Length);
    }

    [Fact]
    public void AddObservation_ShouldRejectDateBeforeStart()
    {
        var cycle = CreateCycle();

        Assert.Throws<ArgumentException>(() =>
            cycle.AddObservation(
                StartDate.AddDays(-1),
                HeatPhase.Proestrus,
                "Invalid date"));
    }

    [Fact]
    public void AddObservation_ShouldRejectFutureDate()
    {
        var cycle = CreateCycle();

        var futureDate =
            DateOnly.FromDateTime(DateTime.Today)
                .AddDays(1);

        Assert.Throws<ArgumentException>(() =>
            cycle.AddObservation(
                futureDate,
                HeatPhase.Proestrus,
                "Future observation"));
    }

    [Fact]
    public void AddObservation_ShouldRejectInvalidPhase()
    {
        var cycle = CreateCycle();

        Assert.Throws<ArgumentException>(() =>
            cycle.AddObservation(
                StartDate,
                (HeatPhase)999,
                "Invalid phase"));
    }


    // ==========================================
    // MEASUREMENT TESTS
    // ==========================================

    [Fact]
    public void AddProgesteroneMeasurement_ShouldCreateEntity()
    {
        var cycle = CreateCycle();

        var level = CreateLevel(5.4m);

        var measuredAt = CreateMeasurementDate(3);

        var measurement =
            cycle.AddProgesteroneMeasurement(
                measuredAt,
                level,
                "  Veterinary laboratory  ",
                "  First measurement  ");

        Assert.NotEqual(Guid.Empty, measurement.Id);

        Assert.Equal(
            cycle.Id,
            measurement.HeatCycleId);

        Assert.Equal(
            measuredAt,
            measurement.MeasuredAt);

        Assert.Equal(level, measurement.Level);

        Assert.Equal(
            "Veterinary laboratory",
            measurement.Laboratory);

        Assert.Equal(
            "First measurement",
            measurement.Notes);

        Assert.NotEqual(
            default,
            measurement.CreatedAt);

        Assert.Single(
            cycle.ProgesteroneMeasurements);

        Assert.NotNull(cycle.UpdatedAt);
    }

    [Fact]
    public void AddProgesteroneMeasurement_ShouldAllowOptionalFields()
    {
        var cycle = CreateCycle();

        var measurement =
            cycle.AddProgesteroneMeasurement(
                CreateMeasurementDate(1),
                CreateLevel());

        Assert.Null(measurement.Laboratory);
        Assert.Null(measurement.Notes);
    }

    [Fact]
    public void AddProgesteroneMeasurement_ShouldNormalizeEmptyFields()
    {
        var cycle = CreateCycle();

        var measurement =
            cycle.AddProgesteroneMeasurement(
                CreateMeasurementDate(1),
                CreateLevel(),
                "   ",
                "");

        Assert.Null(measurement.Laboratory);
        Assert.Null(measurement.Notes);
    }

    [Fact]
    public void AddProgesteroneMeasurement_ShouldRejectNullLevel()
    {
        var cycle = CreateCycle();

        Assert.Throws<ArgumentNullException>(() =>
            cycle.AddProgesteroneMeasurement(
                CreateMeasurementDate(1),
                null!));
    }

    [Fact]
    public void AddProgesteroneMeasurement_ShouldRejectDateBeforeStart()
    {
        var cycle = CreateCycle();

        Assert.Throws<ArgumentException>(() =>
            cycle.AddProgesteroneMeasurement(
                CreateMeasurementDate(-1),
                CreateLevel()));
    }

    [Fact]
    public void AddProgesteroneMeasurement_ShouldRejectFutureDate()
    {
        var cycle = CreateCycle();

        Assert.Throws<ArgumentException>(() =>
            cycle.AddProgesteroneMeasurement(
                DateTimeOffset.UtcNow.AddDays(2),
                CreateLevel()));
    }

    [Fact]
    public void AddProgesteroneMeasurement_ShouldRejectDefaultDate()
    {
        var cycle = CreateCycle();

        Assert.Throws<ArgumentException>(() =>
            cycle.AddProgesteroneMeasurement(
                default,
                CreateLevel()));
    }

    [Fact]
    public void AddProgesteroneMeasurement_ShouldAllowMultipleMeasurements()
    {
        var cycle = CreateCycle();

        cycle.AddProgesteroneMeasurement(
            CreateMeasurementDate(1, 8),
            CreateLevel(2m));

        cycle.AddProgesteroneMeasurement(
            CreateMeasurementDate(1, 18),
            CreateLevel(3m));

        Assert.Equal(
            2,
            cycle.ProgesteroneMeasurements.Count);
    }


    // ==========================================
    // MEASUREMENT QUERY TESTS
    // ==========================================

    [Fact]
    public void GetLatestMeasurement_ShouldReturnNullWhenEmpty()
    {
        var cycle = CreateCycle();

        Assert.Null(
            cycle.GetLatestProgesteroneMeasurement());
    }

    [Fact]
    public void GetLatestMeasurement_ShouldUseMeasurementDate()
    {
        var cycle = CreateCycle();

        var latest =
            cycle.AddProgesteroneMeasurement(
                CreateMeasurementDate(5),
                CreateLevel(8m));

        cycle.AddProgesteroneMeasurement(
            CreateMeasurementDate(2),
            CreateLevel(2m));

        Assert.Equal(
            latest.Id,
            cycle.GetLatestProgesteroneMeasurement()!.Id);
    }

    [Fact]
    public void GetProgesteroneHistory_ShouldReturnEmptyCollection()
    {
        var cycle = CreateCycle();

        Assert.Empty(
            cycle.GetProgesteroneHistory());
    }

    [Fact]
    public void GetProgesteroneHistory_ShouldOrderChronologically()
    {
        var cycle = CreateCycle();

        cycle.AddProgesteroneMeasurement(
            CreateMeasurementDate(5),
            CreateLevel(8m));

        cycle.AddProgesteroneMeasurement(
            CreateMeasurementDate(1),
            CreateLevel(1m));

        cycle.AddProgesteroneMeasurement(
            CreateMeasurementDate(3),
            CreateLevel(4m));

        var values = cycle.GetProgesteroneHistory()
            .Select(x => x.Level.Value)
            .ToArray();

        Assert.Equal(
            new decimal[] { 1m, 4m, 8m },
            values);
    }


    // ==========================================
    // COLLECTION ENCAPSULATION TESTS
    // ==========================================

    [Fact]
    public void Observations_ShouldPreventExternalModification()
    {
        var cycle = CreateCycle();

        var observation = cycle.AddObservation(
            StartDate,
            HeatPhase.Proestrus,
            "Observation");

        var collection =
            Assert.IsAssignableFrom<ICollection<HeatObservation>>(
                cycle.Observations);

        Assert.True(collection.IsReadOnly);

        Assert.Throws<NotSupportedException>(() =>
            collection.Remove(observation));

        Assert.Single(cycle.Observations);
    }

    [Fact]
    public void Measurements_ShouldPreventExternalModification()
    {
        var cycle = CreateCycle();

        var measurement =
            cycle.AddProgesteroneMeasurement(
                CreateMeasurementDate(1),
                CreateLevel());

        var collection =
            Assert.IsAssignableFrom<
                ICollection<ProgesteroneMeasurement>>(
                    cycle.ProgesteroneMeasurements);

        Assert.True(collection.IsReadOnly);

        Assert.Throws<NotSupportedException>(() =>
            collection.Remove(measurement));

        Assert.Single(
            cycle.ProgesteroneMeasurements);
    }


    // ==========================================
    // COMPLETION TESTS
    // ==========================================

    [Fact]
    public void Complete_ShouldCloseCycle()
    {
        var cycle = CreateCycle();

        var endDate = StartDate.AddDays(20);

        cycle.Complete(endDate);

        Assert.Equal(
            HeatCycleStatus.Completed,
            cycle.Status);

        Assert.False(cycle.IsActive);
        Assert.Equal(endDate, cycle.EndDate);
        Assert.Null(cycle.CancellationReason);
        Assert.NotNull(cycle.UpdatedAt);
    }

    [Fact]
    public void Complete_ShouldRejectDateBeforeStart()
    {
        var cycle = CreateCycle();

        Assert.Throws<ArgumentException>(() =>
            cycle.Complete(StartDate.AddDays(-1)));
    }

    [Fact]
    public void Complete_ShouldRejectFutureDate()
    {
        var cycle = CreateCycle();

        var futureDate =
            DateOnly.FromDateTime(DateTime.Today)
                .AddDays(1);

        Assert.Throws<ArgumentException>(() =>
            cycle.Complete(futureDate));
    }

    [Fact]
    public void Complete_ShouldAllowSameDayClosure()
    {
        var cycle = CreateCycle();

        cycle.Complete(StartDate);

        Assert.Equal(
            0,
            cycle.GetDurationInDays());

        Assert.False(cycle.IsActive);
    }

    [Fact]
    public void Complete_ShouldRejectLaterObservations()
    {
        var cycle = CreateCycle();

        cycle.AddObservation(
            StartDate.AddDays(10),
            HeatPhase.Estrus,
            "Observation");

        Assert.Throws<InvalidOperationException>(() =>
            cycle.Complete(StartDate.AddDays(5)));
    }

    [Fact]
    public void Complete_ShouldRejectLaterMeasurements()
    {
        var cycle = CreateCycle();

        cycle.AddProgesteroneMeasurement(
            CreateMeasurementDate(10),
            CreateLevel());

        Assert.Throws<InvalidOperationException>(() =>
            cycle.Complete(StartDate.AddDays(5)));
    }

    [Fact]
    public void Complete_ShouldAllowEventsOnEndDate()
    {
        var cycle = CreateCycle();

        cycle.AddObservation(
            StartDate.AddDays(10),
            HeatPhase.Estrus,
            "Final observation");

        cycle.AddProgesteroneMeasurement(
            CreateMeasurementDate(10),
            CreateLevel());

        cycle.Complete(StartDate.AddDays(10));

        Assert.Equal(
            HeatCycleStatus.Completed,
            cycle.Status);
    }


    // ==========================================
    // CANCELLATION TESTS
    // ==========================================

    [Fact]
    public void Cancel_ShouldCancelCycle()
    {
        var cycle = CreateCycle();

        cycle.Cancel(
            StartDate.AddDays(5),
            "  Incorrect registration  ");

        Assert.Equal(
            HeatCycleStatus.Cancelled,
            cycle.Status);

        Assert.Equal(
            StartDate.AddDays(5),
            cycle.EndDate);

        Assert.Equal(
            "Incorrect registration",
            cycle.CancellationReason);

        Assert.False(cycle.IsActive);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Cancel_ShouldRequireReason(
        string? reason)
    {
        var cycle = CreateCycle();

        Assert.Throws<ArgumentException>(() =>
            cycle.Cancel(
                StartDate.AddDays(5),
                reason!));
    }

    [Fact]
    public void Cancel_ShouldRejectDateBeforeStart()
    {
        var cycle = CreateCycle();

        Assert.Throws<ArgumentException>(() =>
            cycle.Cancel(
                StartDate.AddDays(-1),
                "Incorrect registration"));
    }

    [Fact]
    public void Cancel_ShouldPreserveExistingRecords()
    {
        var cycle = CreateCycle();

        cycle.AddObservation(
            StartDate,
            HeatPhase.Proestrus,
            "Observation");

        cycle.AddProgesteroneMeasurement(
            CreateMeasurementDate(1),
            CreateLevel());

        cycle.Cancel(
            StartDate.AddDays(5),
            "Incorrect registration");

        Assert.Single(cycle.Observations);

        Assert.Single(
            cycle.ProgesteroneMeasurements);
    }


    // ==========================================
    // TERMINAL STATE TESTS
    // ==========================================

    [Theory]
    [InlineData(HeatCycleStatus.Completed)]
    [InlineData(HeatCycleStatus.Cancelled)]
    public void ClosedCycle_ShouldRejectLifecycleModifications(
        HeatCycleStatus status)
    {
        var cycle = CreateCycle();

        if (status == HeatCycleStatus.Completed)
        {
            cycle.Complete(StartDate.AddDays(10));
        }
        else
        {
            cycle.Cancel(
                StartDate.AddDays(10),
                "Cancelled");
        }

        Assert.Throws<InvalidOperationException>(() =>
            cycle.UpdatePhase(HeatPhase.Estrus));

        Assert.Throws<InvalidOperationException>(() =>
            cycle.AddObservation(
                StartDate,
                HeatPhase.Proestrus,
                "Observation"));

        Assert.Throws<InvalidOperationException>(() =>
            cycle.AddProgesteroneMeasurement(
                CreateMeasurementDate(1),
                CreateLevel()));

        Assert.Throws<InvalidOperationException>(() =>
            cycle.Complete(StartDate.AddDays(10)));

        Assert.Throws<InvalidOperationException>(() =>
            cycle.Cancel(
                StartDate.AddDays(10),
                "Cancelled again"));

        Assert.Equal(status, cycle.Status);
    }


    // ==========================================
    // DURATION TESTS
    // ==========================================

    [Fact]
    public void GetDurationInDays_ShouldCalculateActiveCycle()
    {
        var cycle = CreateCycle();

        var today =
            DateOnly.FromDateTime(DateTime.Today);

        int expected =
            today.DayNumber - StartDate.DayNumber;

        Assert.Equal(
            expected,
            cycle.GetDurationInDays());
    }

    [Fact]
    public void GetDurationInDays_ShouldCalculateCompletedCycle()
    {
        var cycle = CreateCycle();

        cycle.Complete(StartDate.AddDays(20));

        Assert.Equal(
            20,
            cycle.GetDurationInDays());
    }

    [Fact]
    public void GetDurationInDays_ShouldCalculateCancelledCycle()
    {
        var cycle = CreateCycle();

        cycle.Cancel(
            StartDate.AddDays(5),
            "Cancelled");

        Assert.Equal(
            5,
            cycle.GetDurationInDays());
    }


    // ==========================================
    // DATE CONTAINMENT TESTS
    // ==========================================

    [Theory]
    [InlineData(-1, false)]
    [InlineData(0, true)]
    [InlineData(5, true)]
    [InlineData(10, true)]
    [InlineData(11, false)]
    public void ContainsDate_ShouldRespectCompletedInterval(
        int daysAfterStart,
        bool expected)
    {
        var cycle = CreateCycle();

        cycle.Complete(StartDate.AddDays(10));

        bool result = cycle.ContainsDate(
            StartDate.AddDays(daysAfterStart));

        Assert.Equal(expected, result);
    }

    [Fact]
    public void ContainsDate_ShouldRejectFutureDateForActiveCycle()
    {
        var cycle = CreateCycle();

        var futureDate =
            DateOnly.FromDateTime(DateTime.Today)
                .AddDays(1);

        Assert.False(
            cycle.ContainsDate(futureDate));
    }

    [Fact]
    public void ContainsDate_ShouldIncludeTodayForActiveCycle()
    {
        var cycle = CreateCycle();

        var today =
            DateOnly.FromDateTime(DateTime.Today);

        Assert.True(
            cycle.ContainsDate(today));
    }

    [Fact]
    public void ContainsDate_ShouldExcludeCancelledCycle()
    {
        var cycle = CreateCycle();

        cycle.Cancel(
            StartDate.AddDays(10),
            "Incorrect registration");

        Assert.False(
            cycle.ContainsDate(StartDate.AddDays(5)));
    }


    // ==========================================
    // NOTES TESTS
    // ==========================================

    [Fact]
    public void UpdateNotes_ShouldNormalizeValue()
    {
        var cycle = CreateCycle();

        cycle.UpdateNotes("  Cycle notes  ");

        Assert.Equal("Cycle notes", cycle.Notes);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void UpdateNotes_ShouldNormalizeEmptyValue(
        string? notes)
    {
        var cycle = CreateCycle();

        cycle.UpdateNotes("Previous notes");
        cycle.UpdateNotes(notes);

        Assert.Null(cycle.Notes);
    }

    [Fact]
    public void UpdateNotes_ShouldAllowCompletedCycle()
    {
        var cycle = CreateCycle();

        cycle.Complete(StartDate.AddDays(10));

        cycle.UpdateNotes("Historical notes");

        Assert.Equal(
            "Historical notes",
            cycle.Notes);

        Assert.False(cycle.IsActive);
    }


    // ==========================================
    // STATE CONSISTENCY TESTS
    // ==========================================

    [Fact]
    public void InvalidObservation_ShouldPreserveState()
    {
        var cycle = CreateCycle();

        var updatedAt = cycle.UpdatedAt;

        Assert.Throws<ArgumentException>(() =>
            cycle.AddObservation(
                StartDate,
                HeatPhase.Proestrus,
                ""));

        Assert.Empty(cycle.Observations);

        Assert.Equal(
            updatedAt,
            cycle.UpdatedAt);
    }

    [Fact]
    public void InvalidMeasurement_ShouldPreserveState()
    {
        var cycle = CreateCycle();

        var updatedAt = cycle.UpdatedAt;

        Assert.Throws<ArgumentNullException>(() =>
            cycle.AddProgesteroneMeasurement(
                CreateMeasurementDate(1),
                null!));

        Assert.Empty(
            cycle.ProgesteroneMeasurements);

        Assert.Equal(
            updatedAt,
            cycle.UpdatedAt);
    }

    [Fact]
    public void InvalidCompletion_ShouldPreserveState()
    {
        var cycle = CreateCycle();

        var updatedAt = cycle.UpdatedAt;

        Assert.Throws<ArgumentException>(() =>
            cycle.Complete(StartDate.AddDays(-1)));

        Assert.True(cycle.IsActive);
        Assert.Null(cycle.EndDate);

        Assert.Equal(
            updatedAt,
            cycle.UpdatedAt);
    }

    [Fact]
    public void InvalidCancellation_ShouldPreserveState()
    {
        var cycle = CreateCycle();

        var updatedAt = cycle.UpdatedAt;

        Assert.Throws<ArgumentException>(() =>
            cycle.Cancel(
                StartDate.AddDays(5),
                ""));

        Assert.True(cycle.IsActive);
        Assert.Null(cycle.EndDate);
        Assert.Null(cycle.CancellationReason);

        Assert.Equal(
            updatedAt,
            cycle.UpdatedAt);
    }

    [Fact]
    public void Modification_ShouldUpdateTimestamp()
    {
        var cycle = CreateCycle();

        cycle.UpdatePhase(HeatPhase.Proestrus);

        Assert.NotNull(cycle.UpdatedAt);

        Assert.True(
            cycle.UpdatedAt.Value >=
            cycle.CreatedAt);
    }
}
