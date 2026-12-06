using System.Globalization;

namespace PxRemConverter;

public enum Unit { Px, Rem, Em }

public readonly struct Conversion
{
    public Conversion(double px, double rem, double em)
    {
        Px = px;
        Rem = rem;
        Em = em;
    }

    public double Px { get; }
    public double Rem { get; }
    public double Em { get; }
}

public static class UnitConverter
{
    /// <summary>Parsuje liczbę. Przyjmuje zarówno kropkę, jak i przecinek jako separator.</summary>
    public static bool TryParse(string? text, out double value)
    {
        var s = (text ?? string.Empty).Trim().Replace(',', '.');
        return double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out value)
               && !double.IsNaN(value) && !double.IsInfinity(value);
    }

    /// <summary>
    /// Przelicza wartość z podanej jednostki na px, rem i em.
    /// baseSize musi być &gt; 0 (bazowy rozmiar czcionki w px).
    /// </summary>
    public static Conversion Calculate(double value, Unit unit, double baseSize)
    {
        double px = unit == Unit.Px ? value : value * baseSize;

        // em zakładamy jako dziedziczony z rodzica o rozmiarze bazowym (jak rem)
        return new Conversion(px, px / baseSize, px / baseSize);
    }

    public static string Format(double value) =>
        value.ToString("0.####", CultureInfo.InvariantCulture);
}
