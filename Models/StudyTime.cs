using System;

namespace Praktuchna_7_Stepoviy.Models;

/// <summary>
/// Варіант 10: Клас StudyTime (тривалість навчання) з перевантаженими операторами.
/// </summary>
public class StudyTime
{
    public int Hours { get; set; }
    public int Minutes { get; set; }

    public StudyTime() : this(0, 0) { }

    public StudyTime(int hours, int minutes)
    {
        // Нормалізація хвилин (наприклад, 90 хв -> 1 год 30 хв)
        int totalMinutes = Math.Max(0, hours * 60 + minutes);
        Hours = totalMinutes / 60;
        Minutes = totalMinutes % 60;
    }

    // ── Арифметичні оператори ─────────────────────────────────────────────
    public static StudyTime operator +(StudyTime t1, StudyTime t2)
    {
        if (t1 == null || t2 == null) throw new ArgumentNullException();
        return new StudyTime(t1.Hours + t2.Hours, t1.Minutes + t2.Minutes);
    }

    public static StudyTime operator -(StudyTime t1, StudyTime t2)
    {
        if (t1 == null || t2 == null) throw new ArgumentNullException();
        int diffMinutes = (t1.Hours * 60 + t1.Minutes) - (t2.Hours * 60 + t2.Minutes);
        return new StudyTime(0, Math.Max(0, diffMinutes));
    }

    public static StudyTime operator *(StudyTime t, int k)
    {
        if (t == null) throw new ArgumentNullException();
        return new StudyTime(t.Hours * k, t.Minutes * k);
    }

    public static StudyTime operator *(int k, StudyTime t) => t * k;

    // ── Унарні оператори ──────────────────────────────────────────────────
    public static StudyTime operator ++(StudyTime t)
    {
        if (t == null) throw new ArgumentNullException();
        return new StudyTime(t.Hours, t.Minutes + 1);
    }

    public static StudyTime operator --(StudyTime t)
    {
        if (t == null) throw new ArgumentNullException();
        int totalMin = t.Hours * 60 + t.Minutes;
        return new StudyTime(0, Math.Max(0, totalMin - 1));
    }

    // ── Оператори порівняння ──────────────────────────────────────────────
    public static bool operator >(StudyTime t1, StudyTime t2)
    {
        if (t1 == null || t2 == null) throw new ArgumentNullException();
        return (t1.Hours * 60 + t1.Minutes) > (t2.Hours * 60 + t2.Minutes);
    }

    public static bool operator <(StudyTime t1, StudyTime t2)
    {
        if (t1 == null || t2 == null) throw new ArgumentNullException();
        return (t1.Hours * 60 + t1.Minutes) < (t2.Hours * 60 + t2.Minutes);
    }

    public static bool operator >=(StudyTime t1, StudyTime t2) => !(t1 < t2);

    public static bool operator <=(StudyTime t1, StudyTime t2) => !(t1 > t2);

    public static bool operator ==(StudyTime t1, StudyTime t2)
    {
        if (ReferenceEquals(t1, t2)) return true;
        if (t1 is null || t2 is null) return false;
        return t1.Hours == t2.Hours && t1.Minutes == t2.Minutes;
    }

    public static bool operator !=(StudyTime t1, StudyTime t2) => !(t1 == t2);

    // ── Приведення типів ──────────────────────────────────────────────────
    // Неявне приведення: StudyTime -> double (тривалість у годинах, наприклад, 1:30 -> 1.5)
    public static implicit operator double(StudyTime t)
    {
        if (t == null) return 0.0;
        return t.Hours + (t.Minutes / 60.0);
    }

    // Явне приведення: int (хвилини) -> StudyTime
    public static explicit operator StudyTime(int totalMinutes)
    {
        return new StudyTime(0, totalMinutes);
    }

    // ── Стандартні методи ────────────────────────────────────────────────
    public override bool Equals(object obj)
    {
        if (obj is StudyTime st) return this == st;
        return false;
    }

    public override int GetHashCode() => HashCode.Combine(Hours, Minutes);

    public override string ToString() => $"{Hours} год. {Minutes} хв.";
}
