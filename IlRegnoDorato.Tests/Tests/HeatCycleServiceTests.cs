
using IlRegnoDorato.Domain.Breeding.Entities;
using IlRegnoDorato.Domain.Breeding.Enums;
using IlRegnoDorato.Domain.Breeding.Services;
using IlRegnoDorato.Domain.Dogs.Entities;
using IlRegnoDorato.Domain.Dogs.Enums;

namespace IlRegnoDorato.Tests.Tests.Breeding;

public class HeatCycleServiceTests
{
    private readonly HeatCycleService _service = new();

    private static readonly DateOnly StartDate =
        new DateOnly(2024, 1, 1);


    // ==========================================
    // HELPERS
    // ==========================================

    private static Dog CreateDog(
        DogSex sex = DogSex.Female)
    {
        return new Dog(
            "Golden Retriever",
            sex,
            new DateOnly(2020, 1, 1));
    }

    private static HeatCycle CreateCompletedCycle(
        Guid dogId,
        DateOnly startDate,
        int duration = 20)
    {
        var cycle = new HeatCycle(
            dogId,
            startDate);

        cycle.Complete(
            startDate.AddDays(duration));

        return cycle;
    }

    private static HeatCycle CreateCancelledCycle(
        Guid dogId,
        DateOnly startDate)
    {
        var cycle = new HeatCycle(
            dogId,
            startDate);

        cycle.Cancel(
            startDate.AddDays(5),
            "Incorrect registration");

        return cycle;
    }


    // ==========================================
    // DOG VALIDATION TESTS
    // ==========================================

    [Fact]
    public void ValidateDog_ShouldAcceptFemale()
    {
        var dog = CreateDog();

        var exception = Record.Exception(() =>
            _service.ValidateDog(dog, StartDate));

        Assert.Null(exception);
    }

    [Theory]
    [InlineData(DogSex.Male)]
    [InlineData(DogSex.Unknown)]
    public void ValidateDog_ShouldRejectInvalidSex(
        DogSex sex)
    {
        var dog = CreateDog(sex);

        Assert.Throws<InvalidOperationException>(() =>
            _service.ValidateDog(dog, StartDate));
    }

    [Fact]
    public void ValidateDog_ShouldRejectNullDog()
    {
        Assert.Throws<ArgumentNullException>(() =>
            _service.ValidateDog(null!, StartDate));
    }

    [Fact]
    public void ValidateDog_ShouldRejectDateBeforeBirth()
    {
        var dog = CreateDog();

        Assert.Throws<InvalidOperationException>(() =>
            _service.ValidateDog(
                dog,
                dog.BirthDate.AddDays(-1)));
    }

    [Fact]
    public void ValidateDog_ShouldRejectBirthDate()
    {
        var dog = CreateDog();

        Assert.Throws<InvalidOperationException>(() =>
            _service.ValidateDog(
                dog,
                dog.BirthDate));
    }

    [Fact]
    public void ValidateDog_ShouldRejectDateAfterDeath()
    {
        var dog = CreateDog();

        dog.MarkAsDeceased(
            StartDate.AddDays(10));

        Assert.Throws<InvalidOperationException>(() =>
            _service.ValidateDog(
                dog,
                StartDate.AddDays(11)));
    }

    [Fact]
    public void ValidateDog_ShouldAllowHistoricalDateBeforeDeath()
    {
        var dog = CreateDog();

        dog.MarkAsDeceased(
            StartDate.AddDays(10));

        var exception = Record.Exception(() =>
            _service.ValidateDog(
                dog,
                StartDate));

        Assert.Null(exception);
    }


    // ==========================================
    // CYCLE CREATION TESTS
    // ==========================================

    [Fact]
    public void CreateCycle_ShouldCreateFirstCycle()
    {
        var dog = CreateDog();

        var cycle = _service.CreateCycle(
            dog,
            StartDate,
            Array.Empty<HeatCycle>());

        Assert.Equal(dog.Id, cycle.DogId);
        Assert.Equal(StartDate, cycle.StartDate);
        Assert.True(cycle.IsActive);
    }

    [Fact]
    public void CreateCycle_ShouldRejectNullHistory()
    {
        var dog = CreateDog();

        Assert.Throws<ArgumentNullException>(() =>
            _service.CreateCycle(
                dog,
                StartDate,
                null!));
    }

    [Fact]
    public void CreateCycle_ShouldRejectDeceasedDog()
    {
        var dog = CreateDog();

        dog.MarkAsDeceased(
            StartDate.AddDays(10));

        Assert.Throws<InvalidOperationException>(() =>
            _service.CreateCycle(
                dog,
                StartDate,
                Array.Empty<HeatCycle>()));
    }

    [Fact]
    public void CreateCycle_ShouldRejectExistingActiveCycle()
    {
        var dog = CreateDog();

        var existing = new HeatCycle(
            dog.Id,
            StartDate);

        Assert.Throws<InvalidOperationException>(() =>
            _service.CreateCycle(
                dog,
                StartDate.AddDays(30),
                new[] { existing }));
    }

    [Fact]
    public void CreateCycle_ShouldIgnoreOtherDogsActiveCycles()
    {
        var dog = CreateDog();

        var otherDog = CreateDog();

        var existing = new HeatCycle(
            otherDog.Id,
            StartDate);

        var cycle = _service.CreateCycle(
            dog,
            StartDate,
            new[] { existing });

        Assert.Equal(dog.Id, cycle.DogId);
        Assert.True(cycle.IsActive);
    }

    [Fact]
    public void CreateCycle_ShouldAllowCycleAfterCompletedCycle()
    {
        var dog = CreateDog();

        var existing = CreateCompletedCycle(
            dog.Id,
            StartDate);

        var cycle = _service.CreateCycle(
            dog,
            StartDate.AddDays(180),
            new[] { existing });

        Assert.True(cycle.IsActive);
    }

    [Fact]
    public void CreateCycle_ShouldRejectOverlappingCycle()
    {
        var dog = CreateDog();

        var existing = CreateCompletedCycle(
            dog.Id,
            StartDate);

        Assert.Throws<InvalidOperationException>(() =>
            _service.CreateCycle(
                dog,
                StartDate.AddDays(10),
                new[] { existing }));
    }

    [Fact]
    public void CreateCycle_ShouldRejectSameDayAsPreviousEnd()
    {
        var dog = CreateDog();

        var existing = CreateCompletedCycle(
            dog.Id,
            StartDate,
            20);

        Assert.Throws<InvalidOperationException>(() =>
            _service.CreateCycle(
                dog,
                StartDate.AddDays(20),
                new[] { existing }));
    }

    [Fact]
    public void CreateCycle_ShouldAllowDayAfterPreviousEnd()
    {
        var dog = CreateDog();

        var existing = CreateCompletedCycle(
            dog.Id,
            StartDate,
            20);

        var cycle = _service.CreateCycle(
            dog,
            StartDate.AddDays(21),
            new[] { existing });

        Assert.True(cycle.IsActive);
    }

    [Fact]
    public void CreateCycle_ShouldIgnoreCancelledCycles()
    {
        var dog = CreateDog();

        var existing = CreateCancelledCycle(
            dog.Id,
            StartDate);

        var cycle = _service.CreateCycle(
            dog,
            StartDate,
            new[] { existing });

        Assert.True(cycle.IsActive);
    }

    [Fact]
    public void CreateCycle_ShouldNotRequireActiveBreedingStatus()
    {
        var dog = CreateDog();

        var cycle = _service.CreateCycle(
            dog,
            StartDate,
            Array.Empty<HeatCycle>());

        Assert.Equal(
            DogBreedingStatus.NotEvaluated,
            dog.BreedingStatus);

        Assert.True(cycle.IsActive);
    }

    [Fact]
    public void CreateCycle_ShouldRejectFutureStartDate()
    {
        var dog = CreateDog();

        var futureDate =
            DateOnly.FromDateTime(DateTime.Today)
                .AddDays(1);

        Assert.Throws<ArgumentException>(() =>
            _service.CreateCycle(
                dog,
                futureDate,
                Array.Empty<HeatCycle>()));
    }


    // ==========================================
    // HISTORY TESTS
    // ==========================================

    [Fact]
    public void GetCycleHistory_ShouldReturnEmptyCollection()
    {
        var result = _service.GetCycleHistory(
            Guid.NewGuid(),
            Array.Empty<HeatCycle>());

        Assert.Empty(result);
    }

    [Fact]
    public void GetCycleHistory_ShouldFilterByDog()
    {
        var dog = CreateDog();
        var otherDog = CreateDog();

        var first = CreateCompletedCycle(
            dog.Id,
            StartDate);

        var second = CreateCompletedCycle(
            otherDog.Id,
            StartDate);

        var result = _service.GetCycleHistory(
            dog.Id,
            new[] { first, second });

        Assert.Single(result);
        Assert.Contains(first, result);
        Assert.DoesNotContain(second, result);
    }

    [Fact]
    public void GetCycleHistory_ShouldOrderDescending()
    {
        var dog = CreateDog();

        var first = CreateCompletedCycle(
            dog.Id,
            StartDate);

        var second = CreateCompletedCycle(
            dog.Id,
            StartDate.AddDays(180));

        var third = CreateCompletedCycle(
            dog.Id,
            StartDate.AddDays(360));

        var result = _service.GetCycleHistory(
            dog.Id,
            new[] { second, first, third });

        Assert.Equal(
            new[] { third.Id, second.Id, first.Id },
            result.Select(x => x.Id).ToArray());
    }

    [Fact]
    public void GetCycleHistory_ShouldIncludeCancelledCycles()
    {
        var dog = CreateDog();

        var cancelled = CreateCancelledCycle(
            dog.Id,
            StartDate);

        var result = _service.GetCycleHistory(
            dog.Id,
            new[] { cancelled });

        Assert.Single(result);
        Assert.Contains(cancelled, result);
    }

    [Fact]
    public void GetCycleHistory_ShouldRejectEmptyDogId()
    {
        Assert.Throws<ArgumentException>(() =>
            _service.GetCycleHistory(
                Guid.Empty,
                Array.Empty<HeatCycle>()));
    }

    [Fact]
    public void GetCycleHistory_ShouldRejectNullHistory()
    {
        Assert.Throws<ArgumentNullException>(() =>
            _service.GetCycleHistory(
                Guid.NewGuid(),
                null!));
    }


    // ==========================================
    // LATEST CYCLE TESTS
    // ==========================================

    [Fact]
    public void GetLatestCycle_ShouldReturnNullWhenEmpty()
    {
        var result = _service.GetLatestCycle(
            Guid.NewGuid(),
            Array.Empty<HeatCycle>());

        Assert.Null(result);
    }

    [Fact]
    public void GetLatestCycle_ShouldReturnMostRecentCycle()
    {
        var dog = CreateDog();

        var first = CreateCompletedCycle(
            dog.Id,
            StartDate);

        var second = new HeatCycle(
            dog.Id,
            StartDate.AddDays(180));

        var result = _service.GetLatestCycle(
            dog.Id,
            new[] { first, second });

        Assert.Equal(second.Id, result!.Id);
    }

    [Fact]
    public void GetLatestCycle_ShouldIgnoreCancelledCycle()
    {
        var dog = CreateDog();

        var completed = CreateCompletedCycle(
            dog.Id,
            StartDate);

        var cancelled = CreateCancelledCycle(
            dog.Id,
            StartDate.AddDays(180));

        var result = _service.GetLatestCycle(
            dog.Id,
            new[] { completed, cancelled });

        Assert.Equal(completed.Id, result!.Id);
    }

    [Fact]
    public void GetLatestCycle_ShouldReturnNullForOnlyCancelledCycles()
    {
        var dog = CreateDog();

        var cancelled = CreateCancelledCycle(
            dog.Id,
            StartDate);

        var result = _service.GetLatestCycle(
            dog.Id,
            new[] { cancelled });

        Assert.Null(result);
    }


    // ==========================================
    // AVERAGE INTERVAL TESTS
    // ==========================================

    [Fact]
    public void GetAverageInterval_ShouldReturnNullWhenEmpty()
    {
        var result =
            _service.GetAverageCycleIntervalInDays(
                Guid.NewGuid(),
                Array.Empty<HeatCycle>());

        Assert.Null(result);
    }

    [Fact]
    public void GetAverageInterval_ShouldReturnNullForSingleCycle()
    {
        var dog = CreateDog();

        var cycle = CreateCompletedCycle(
            dog.Id,
            StartDate);

        var result =
            _service.GetAverageCycleIntervalInDays(
                dog.Id,
                new[] { cycle });

        Assert.Null(result);
    }

    [Fact]
    public void GetAverageInterval_ShouldCalculateTwoCycles()
    {
        var dog = CreateDog();

        var first = CreateCompletedCycle(
            dog.Id,
            StartDate);

        var second = CreateCompletedCycle(
            dog.Id,
            StartDate.AddDays(180));

        var result =
            _service.GetAverageCycleIntervalInDays(
                dog.Id,
                new[] { first, second });

        Assert.NotNull(result);
        Assert.Equal(180d, result.Value);
    }

    [Fact]
    public void GetAverageInterval_ShouldCalculateMultipleCycles()
    {
        var dog = CreateDog();

        var first = CreateCompletedCycle(
            dog.Id,
            StartDate);

        var second = CreateCompletedCycle(
            dog.Id,
            StartDate.AddDays(180));

        var third = CreateCompletedCycle(
            dog.Id,
            StartDate.AddDays(380));

        var result =
            _service.GetAverageCycleIntervalInDays(
                dog.Id,
                new[] { third, first, second });

        Assert.NotNull(result);
        Assert.Equal(190d, result.Value);
    }

    [Fact]
    public void GetAverageInterval_ShouldIgnoreCancelledCycles()
    {
        var dog = CreateDog();

        var first = CreateCompletedCycle(
            dog.Id,
            StartDate);

        var cancelled = CreateCancelledCycle(
            dog.Id,
            StartDate.AddDays(90));

        var second = CreateCompletedCycle(
            dog.Id,
            StartDate.AddDays(180));

        var result =
            _service.GetAverageCycleIntervalInDays(
                dog.Id,
                new[] { first, cancelled, second });

        Assert.NotNull(result);
        Assert.Equal(180d, result.Value);
    }

    [Fact]
    public void GetAverageInterval_ShouldIgnoreActiveCycles()
    {
        var dog = CreateDog();

        var first = CreateCompletedCycle(
            dog.Id,
            StartDate);

        var second = CreateCompletedCycle(
            dog.Id,
            StartDate.AddDays(180));

        var active = new HeatCycle(
            dog.Id,
            StartDate.AddDays(400));

        var result =
            _service.GetAverageCycleIntervalInDays(
                dog.Id,
                new[] { first, second, active });

        Assert.NotNull(result);
        Assert.Equal(180d, result.Value);
    }

    [Fact]
    public void GetAverageInterval_ShouldIgnoreOtherDogs()
    {
        var dog = CreateDog();
        var otherDog = CreateDog();

        var first = CreateCompletedCycle(
            dog.Id,
            StartDate);

        var otherCycle = CreateCompletedCycle(
            otherDog.Id,
            StartDate.AddDays(90));

        var second = CreateCompletedCycle(
            dog.Id,
            StartDate.AddDays(180));

        var result =
            _service.GetAverageCycleIntervalInDays(
                dog.Id,
                new[] { first, otherCycle, second });

        Assert.NotNull(result);
        Assert.Equal(180d, result.Value);
    }

    [Fact]
    public void GetAverageInterval_ShouldHandleFractionalAverage()
    {
        var dog = CreateDog();

        var first = CreateCompletedCycle(
            dog.Id,
            StartDate);

        var second = CreateCompletedCycle(
            dog.Id,
            StartDate.AddDays(180));

        var third = CreateCompletedCycle(
            dog.Id,
            StartDate.AddDays(361));

        var result =
            _service.GetAverageCycleIntervalInDays(
                dog.Id,
                new[] { first, second, third });

        Assert.NotNull(result);
        Assert.Equal(180.5d, result.Value);
    }
}
