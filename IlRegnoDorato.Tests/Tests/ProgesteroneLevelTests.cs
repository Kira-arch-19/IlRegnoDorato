
using IlRegnoDorato.Domain.Breeding.Enums;
using IlRegnoDorato.Domain.Breeding.ValueObjects;

namespace IlRegnoDorato.Tests.Tests.Breeding;

public class ProgesteroneLevelTests
{
    // ==========================================
    // CONSTRUCTOR TESTS
    // ==========================================

    [Fact]
    public void Constructor_ShouldInitializeValue()
    {
        var level = new ProgesteroneLevel(
            5.4m,
            ProgesteroneUnit.NanogramsPerMilliliter);

        Assert.Equal(5.4m, level.Value);

        Assert.Equal(
            ProgesteroneUnit.NanogramsPerMilliliter,
            level.Unit);
    }

    [Fact]
    public void Constructor_ShouldAcceptZero()
    {
        var level = new ProgesteroneLevel(
            0m,
            ProgesteroneUnit.NanogramsPerMilliliter);

        Assert.Equal(0m, level.Value);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(-10)]
    [InlineData(-100)]
    public void Constructor_ShouldRejectNegativeValue(
        int value)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new ProgesteroneLevel(
                value,
                ProgesteroneUnit.NanogramsPerMilliliter));
    }

    [Theory]
    [InlineData((ProgesteroneUnit)0)]
    [InlineData((ProgesteroneUnit)(-1))]
    [InlineData((ProgesteroneUnit)999)]
    public void Constructor_ShouldRejectInvalidUnit(
        ProgesteroneUnit unit)
    {
        Assert.Throws<ArgumentException>(() =>
            new ProgesteroneLevel(5m, unit));
    }


    // ==========================================
    // CONVERSION TESTS
    // ==========================================

    [Fact]
    public void ToNanogramsPerMilliliter_ShouldPreserveValue()
    {
        var level = new ProgesteroneLevel(
            5m,
            ProgesteroneUnit.NanogramsPerMilliliter);

        Assert.Equal(
            5m,
            level.ToNanogramsPerMilliliter());
    }

    [Fact]
    public void ToNanomolesPerLiter_ShouldPreserveValue()
    {
        var level = new ProgesteroneLevel(
            15.9m,
            ProgesteroneUnit.NanomolesPerLiter);

        Assert.Equal(
            15.9m,
            level.ToNanomolesPerLiter());
    }

    [Fact]
    public void ToNanomolesPerLiter_ShouldConvertNanograms()
    {
        var level = new ProgesteroneLevel(
            5m,
            ProgesteroneUnit.NanogramsPerMilliliter);

        Assert.Equal(
            15.9m,
            level.ToNanomolesPerLiter());
    }

    [Fact]
    public void ToNanogramsPerMilliliter_ShouldConvertNanomoles()
    {
        var level = new ProgesteroneLevel(
            15.9m,
            ProgesteroneUnit.NanomolesPerLiter);

        Assert.Equal(
            5m,
            level.ToNanogramsPerMilliliter());
    }

    [Fact]
    public void Conversion_ShouldHandleZero()
    {
        var level = new ProgesteroneLevel(
            0m,
            ProgesteroneUnit.NanomolesPerLiter);

        Assert.Equal(
            0m,
            level.ToNanogramsPerMilliliter());
    }

    [Fact]
    public void Conversion_ShouldPreserveOriginalValue()
    {
        var level = new ProgesteroneLevel(
            5m,
            ProgesteroneUnit.NanogramsPerMilliliter);

        _ = level.ToNanomolesPerLiter();

        Assert.Equal(5m, level.Value);

        Assert.Equal(
            ProgesteroneUnit.NanogramsPerMilliliter,
            level.Unit);
    }


    // ==========================================
    // VALUE EQUALITY TESTS
    // ==========================================

    [Fact]
    public void Equality_ShouldReturnTrueForIdenticalValues()
    {
        var first = new ProgesteroneLevel(
            5m,
            ProgesteroneUnit.NanogramsPerMilliliter);

        var second = new ProgesteroneLevel(
            5m,
            ProgesteroneUnit.NanogramsPerMilliliter);

        Assert.Equal(first, second);
    }

    [Fact]
    public void Equality_ShouldReturnFalseForDifferentValues()
    {
        var first = new ProgesteroneLevel(
            5m,
            ProgesteroneUnit.NanogramsPerMilliliter);

        var second = new ProgesteroneLevel(
            6m,
            ProgesteroneUnit.NanogramsPerMilliliter);

        Assert.NotEqual(first, second);
    }

    [Fact]
    public void Equality_ShouldPreserveOriginalMeasurementUnit()
    {
        var first = new ProgesteroneLevel(
            5m,
            ProgesteroneUnit.NanogramsPerMilliliter);

        var second = new ProgesteroneLevel(
            15.9m,
            ProgesteroneUnit.NanomolesPerLiter);

        Assert.NotEqual(first, second);

        Assert.Equal(
            first.ToNanogramsPerMilliliter(),
            second.ToNanogramsPerMilliliter());
    }


    // ==========================================
    // DISPLAY TESTS
    // ==========================================

    [Fact]
    public void ToString_ShouldDisplayNanogramSymbol()
    {
        var level = new ProgesteroneLevel(
            5m,
            ProgesteroneUnit.NanogramsPerMilliliter);

        Assert.Equal("5 ng/mL", level.ToString());
    }

    [Fact]
    public void ToString_ShouldDisplayNanomoleSymbol()
    {
        var level = new ProgesteroneLevel(
            15m,
            ProgesteroneUnit.NanomolesPerLiter);

        Assert.Equal("15 nmol/L", level.ToString());
    }
}
