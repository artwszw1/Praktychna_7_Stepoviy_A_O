using System;

namespace Praktuchna_7_Stepoviy.Models;

/// <summary>
/// Клас оцінки GradePoint (діапазон 0-10) з перевантаженими операторами.
/// </summary>
public class GradePoint
{
    private double _value;

    public double Value
    {
        get => _value;
        set
        {
            if (value < 0.0 || value > 10.0)
                throw new ArgumentOutOfRangeException(nameof(value), "Оцінка має бути в діапазоні від 0 до 10.");
            _value = value;
        }
    }

    public GradePoint(double value)
    {
        Value = value;
    }

    // ── Арифметичні оператори ─────────────────────────────────────────────
    public static GradePoint operator +(GradePoint g1, GradePoint g2)
    {
        if (g1 == null || g2 == null) throw new ArgumentNullException();
        return new GradePoint(Math.Min(10.0, g1.Value + g2.Value));
    }

    // ── Унарні оператори ──────────────────────────────────────────────────
    public static GradePoint operator ++(GradePoint g)
    {
        if (g == null) throw new ArgumentNullException();
        return new GradePoint(Math.Min(10.0, g.Value + 1.0));
    }

    public static GradePoint operator --(GradePoint g)
    {
        if (g == null) throw new ArgumentNullException();
        return new GradePoint(Math.Max(0.0, g.Value - 1.0));
    }

    // ── Логічні оператори (true/false) ────────────────────────────────────
    public static bool operator true(GradePoint g)
    {
        if (g == null) return false;
        return g.Value >= 8.0;
    }

    public static bool operator false(GradePoint g)
    {
        if (g == null) return true;
        return g.Value < 8.0;
    }

    // ── Оператори порівняння ──────────────────────────────────────────────
    public static bool operator >(GradePoint g1, GradePoint g2)
    {
        if (g1 == null || g2 == null) throw new ArgumentNullException();
        return g1.Value > g2.Value;
    }

    public static bool operator <(GradePoint g1, GradePoint g2)
    {
        if (g1 == null || g2 == null) throw new ArgumentNullException();
        return g1.Value < g2.Value;
    }

    public static bool operator >=(GradePoint g1, GradePoint g2)
    {
        if (g1 == null || g2 == null) throw new ArgumentNullException();
        return g1.Value >= g2.Value;
    }

    public static bool operator <=(GradePoint g1, GradePoint g2)
    {
        if (g1 == null || g2 == null) throw new ArgumentNullException();
        return g1.Value <= g2.Value;
    }

    public static bool operator ==(GradePoint g1, GradePoint g2)
    {
        if (ReferenceEquals(g1, g2)) return true;
        if (g1 is null || g2 is null) return false;
        return Math.Abs(g1.Value - g2.Value) < 0.0001;
    }

    public static bool operator !=(GradePoint g1, GradePoint g2) => !(g1 == g2);

    // ── Неявні приведення типу ────────────────────────────────────────────
    public static implicit operator double(GradePoint g)
    {
        return g?._value ?? 0.0;
    }

    public static implicit operator GradePoint(double d)
    {
        // Нормалізуємо значення при неявному приведенні для безпеки
        double val = Math.Clamp(d, 0.0, 10.0);
        return new GradePoint(val);
    }

    // ── Стандартні методи ────────────────────────────────────────────────
    public override bool Equals(object obj)
    {
        if (obj is GradePoint gp) return this == gp;
        if (obj is double d) return Math.Abs(Value - d) < 0.0001;
        return false;
    }

    public override int GetHashCode() => Value.GetHashCode();

    public override string ToString() => Value.ToString("F1");
}
