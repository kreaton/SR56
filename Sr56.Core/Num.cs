using System.Globalization;

namespace Sr56.Core;

/// <summary>Raised when a result does not fit the calculator; carries the value the display flashes.</summary>
public sealed class CalcError(Num shown) : Exception("SR-56 error condition")
{
    public Num Shown { get; } = shown;
}

/// <summary>
/// A 13-digit decimal floating point number, like the registers of the SR-56.
/// Value = Mant * 10^(Exp - 12), with 10^12 &lt;= |Mant| &lt; 10^13 (or Mant = 0).
/// </summary>
public readonly record struct Num
{
    const long Lo = 1_000_000_000_000, Hi = 10_000_000_000_000;

    public long Mant { get; }
    public int Exp { get; }

    Num(long mant, int exp) { Mant = mant; Exp = exp; }

    public static readonly Num Zero = default;
    public static readonly Num One = new(Lo, 0);
    /// <summary>The 12-digit value of pi the calculator uses.</summary>
    public static readonly Num Pi = new(3_141_592_653_590, 0);
    public static readonly Num Max = new(9_999_999_999_000, 99);
    public static readonly Num Min = new(Lo, -99);

    public bool IsZero => Mant == 0;
    public int Sign => Math.Sign(Mant);
    public Num Abs() => new(Math.Abs(Mant), Exp);
    public static Num operator -(Num a) => new(-a.Mant, a.Exp);

    /// <summary>Builds m * 10^e, rounded to 13 digits; throws on overflow and underflow.</summary>
    public static Num Make(Int128 m, int e)
    {
        if (m == 0) return Zero;
        bool neg = m < 0;
        if (neg) m = -m;
        int digits = 0;
        for (var t = m; t > 0; t /= 10) digits++;
        int drop = digits - 13;
        if (drop > 0)
        {
            m = (m + Pow10(drop) / 2) / Pow10(drop);
            if (m == Hi) { m = Lo; drop++; }
        }
        else m *= Pow10(-drop);
        int exp = e + drop + 12;
        var r = new Num(neg ? -(long)m : (long)m, exp);
        if (exp > 99 || (exp == 99 && (long)m > Max.Mant)) throw new CalcError(neg ? -Max : Max);
        if (exp < -99) throw new CalcError(neg ? -Min : Min);
        return r;
    }

    static Int128 Pow10(int n)
    {
        Int128 r = 1;
        while (n-- > 0) r *= 10;
        return r;
    }

    public static Num operator +(Num a, Num b)
    {
        if (a.IsZero) return b;
        if (b.IsZero) return a;
        if (a.Exp < b.Exp) (a, b) = (b, a);
        int d = a.Exp - b.Exp;
        if (d > 15) return a;
        return Make(a.Mant * Pow10(d) + b.Mant, b.Exp - 12);
    }

    public static Num operator -(Num a, Num b) => a + -b;
    public static Num operator *(Num a, Num b) => Make((Int128)a.Mant * b.Mant, a.Exp + b.Exp - 24);

    public static Num operator /(Num a, Num b)
    {
        if (b.IsZero) throw new CalcError(a.Sign < 0 ? -Max : Max);
        // 20 extra digits keep the rounding of the 13th digit right.
        return Make(a.Mant * Pow10(20) / b.Mant, a.Exp - b.Exp - 20);
    }

    /// <summary>Rounds to a number of significant digits (at most 13).</summary>
    public Num Round(int digits)
    {
        if (IsZero || digits >= 13) return this;
        long unit = (long)Pow10(13 - digits);
        long m = (Math.Abs(Mant) + unit / 2) / unit * unit;
        int e = Exp;
        if (m >= Hi) { m /= 10; e++; }
        return new(Mant < 0 ? -m : m, e);
    }

    /// <summary>Discards the fraction.</summary>
    public Num Int()
    {
        if (Exp < 0) return Zero;
        if (Exp >= 12) return this;
        long unit = (long)Pow10(12 - Exp);
        return new(Mant / unit * unit, Exp);
    }

    public int CompareTo(Num b) => (this.Sign, b.Sign) switch
    {
        var (s, t) when s != t => s.CompareTo(t),
        (0, _) => 0,
        var (s, _) => Exp != b.Exp ? s * Exp.CompareTo(b.Exp) : Mant.CompareTo(b.Mant),
    };

    public double ToDouble() => double.Parse($"{Mant}E{Exp - 12}", CultureInfo.InvariantCulture);

    public static Num From(double d)
    {
        if (double.IsNaN(d) || double.IsInfinity(d)) throw new CalcError(d < 0 ? -Max : Max);
        if (d == 0) return Zero;
        var s = d.ToString("E12", CultureInfo.InvariantCulture);
        int e = s.IndexOf('E');
        return Make(long.Parse(s[..e].Replace(".", ""), CultureInfo.InvariantCulture),
                    int.Parse(s[(e + 1)..], CultureInfo.InvariantCulture) - 12);
    }

    public static implicit operator Num(int i) => Make(i, 0);

    public override string ToString() => Formatter.Format(this, false, null).ToString();
}

/// <summary>Display text: the ten-digit mantissa part and the optional exponent ("-06", " 23").</summary>
public readonly record struct DisplayText(string Mantissa, string Exponent = "")
{
    public override string ToString() => Mantissa + Exponent;
}

public static class Formatter
{
    /// <summary>Formats a register value the way the SR-56 shows it.</summary>
    /// <param name="fix">Decimal places 0-8, or null for full significance.</param>
    public static DisplayText Format(Num v, bool scientific, int? fix)
    {
        if (!scientific && !v.IsZero)
            scientific = v.Exp < -10 || v.Round(10).Exp >= 10;

        if (scientific)
        {
            var r = v.Round(fix is { } n ? n + 1 : 10);
            // Rounding 9.9999999995E99 up would need a third exponent digit; Num.Max prevents it.
            var text = Place(r.Mant, 12, fix ?? 9, fix is null);
            return new(text, (r.Exp < 0 ? "-" : " ") + Math.Abs(r.IsZero ? 0 : r.Exp).ToString("00"));
        }

        // Round first: 99.9999999999 needs three integer digits, not two.
        int intDigits = v.IsZero ? 0 : Math.Max(0, v.Round(10).Exp + 1);
        int places = 10 - intDigits;
        bool strip = fix is null;
        if (fix is { } f) places = Math.Min(places, f);
        return new(Place(v.Mant, 12 - v.Exp, places, strip));
    }

    // Writes mant / 10^scale with the given number of decimals.
    static string Place(long mant, int scale, int places, bool strip)
    {
        bool neg = mant < 0;
        Int128 m = Math.Abs(mant);
        int drop = scale - places;
        Int128 p = 1;
        for (int i = 0; i < Math.Abs(drop); i++) p *= 10;
        m = drop > 0 ? (m + p / 2) / p : m * p;
        var s = m.ToString(CultureInfo.InvariantCulture).PadLeft(places + 1, '0');
        var whole = s[..^places];
        var frac = s[^places..];
        if (strip) frac = frac.TrimEnd('0');
        // Ten decimals fill the display, so the leading zero is dropped.
        if (whole == "0" && frac.Length >= 10) whole = "";
        return (neg && m != 0 ? "-" : "") + whole + "." + frac;
    }
}
