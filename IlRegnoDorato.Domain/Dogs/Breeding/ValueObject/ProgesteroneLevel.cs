
using IlRegnoDorato.Domain.Breeding.Enums;

namespace IlRegnoDorato.Domain.Breeding.ValueObjects;

public sealed record ProgesteroneLevel
{
    private const decimal ConversionFactor = 3.18m;

    public decimal Value { get; }

    public ProgesteroneUnit Unit { get; }


    // ==========================================
    // CONSTRUCTOR
    // ==========================================

    public ProgesteroneLevel(
        decimal value,
        ProgesteroneUnit unit)
    {
        if (value < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(value),
                "Il valore non può essere negativo.");
        }

        if (!Enum.IsDefined(unit))
        {
            throw new ArgumentException(
                "L'unità di misura non è valida.",
                nameof(unit));
        }

        Value = value;
        Unit = unit;
    }


    // ==========================================
    // CONVERSIONS
    // ==========================================

    public decimal ToNanogramsPerMilliliter()
    {
        return Unit switch
        {
            ProgesteroneUnit.NanogramsPerMilliliter
                => Value,

            ProgesteroneUnit.NanomolesPerLiter
                => Value / ConversionFactor,

            _ => throw new InvalidOperationException(
                "Unità di misura non supportata.")
        };
    }

    public decimal ToNanomolesPerLiter()
    {
        return Unit switch
        {
            ProgesteroneUnit.NanomolesPerLiter
                => Value,

            ProgesteroneUnit.NanogramsPerMilliliter
                => Value * ConversionFactor,

            _ => throw new InvalidOperationException(
                "Unità di misura non supportata.")
        };
    }


    // ==========================================
    // DISPLAY
    // ==========================================

    public override string ToString()
    {
        string symbol = Unit switch
        {
            ProgesteroneUnit.NanogramsPerMilliliter
                => "ng/mL",

            ProgesteroneUnit.NanomolesPerLiter
                => "nmol/L",

            _ => throw new InvalidOperationException()
        };

        return $"{Value:0.##} {symbol}";
    }
}
