using System;

namespace Praktuchna_7_Stepoviy.Models;

/// <summary>
/// Клас тривимірного вектора (X, Y, Z) з перевантаженими операторами.
/// </summary>
public class Vector
{
    public double X { get; set; }
    public double Y { get; set; }
    public double Z { get; set; }

    public Vector() : this(0, 0, 0) { }

    public Vector(double x, double y, double z)
    {
        X = x;
        Y = y;
        Z = z;
    }

    // ── Арифметичні оператори ─────────────────────────────────────────────
    public static Vector operator +(Vector v1, Vector v2)
    {
        if (v1 == null || v2 == null) throw new ArgumentNullException();
        return new Vector(v1.X + v2.X, v1.Y + v2.Y, v1.Z + v2.Z);
    }

    public static Vector operator -(Vector v1, Vector v2)
    {
        if (v1 == null || v2 == null) throw new ArgumentNullException();
        return new Vector(v1.X - v2.X, v1.Y - v2.Y, v1.Z - v2.Z);
    }

    public static Vector operator *(Vector v, double k)
    {
        if (v == null) throw new ArgumentNullException();
        return new Vector(v.X * k, v.Y * k, v.Z * k);
    }

    public static Vector operator *(double k, Vector v) => v * k;

    // ── Унарні оператори ──────────────────────────────────────────────────
    public static Vector operator ++(Vector v)
    {
        if (v == null) throw new ArgumentNullException();
        return new Vector(v.X + 1, v.Y + 1, v.Z + 1);
    }

    public static Vector operator --(Vector v)
    {
        if (v == null) throw new ArgumentNullException();
        return new Vector(v.X - 1, v.Y - 1, v.Z - 1);
    }

    // ── Оператори порівняння ──────────────────────────────────────────────
    public static bool operator ==(Vector v1, Vector v2)
    {
        if (ReferenceEquals(v1, v2)) return true;
        if (v1 is null || v2 is null) return false;
        return Math.Abs(v1.X - v2.X) < 0.0001 &&
               Math.Abs(v1.Y - v2.Y) < 0.0001 &&
               Math.Abs(v1.Z - v2.Z) < 0.0001;
    }

    public static bool operator !=(Vector v1, Vector v2) => !(v1 == v2);

    public static bool operator >(Vector v1, Vector v2)
    {
        if (v1 == null || v2 == null) throw new ArgumentNullException();
        return (double)v1 > (double)v2;
    }

    public static bool operator <(Vector v1, Vector v2)
    {
        if (v1 == null || v2 == null) throw new ArgumentNullException();
        return (double)v1 < (double)v2;
    }

    // ── Приведення типу ───────────────────────────────────────────────────
    public static implicit operator double(Vector v)
    {
        if (v == null) return 0.0;
        return Math.Sqrt(v.X * v.X + v.Y * v.Y + v.Z * v.Z);
    }

    // ── Стандартні методи ────────────────────────────────────────────────
    public override bool Equals(object obj)
    {
        if (obj is Vector v) return this == v;
        return false;
    }

    public override int GetHashCode() => HashCode.Combine(X, Y, Z);

    public override string ToString() => $"({X:F2}; {Y:F2}; {Z:F2}) [довжина: {((double)this):F2}]";
}
