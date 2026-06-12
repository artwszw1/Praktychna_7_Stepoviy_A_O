using System;

namespace Praktuchna_7_Stepoviy.Models;

public readonly struct GradeRecord : IEquatable<GradeRecord>
{
    public string Subject { get; }
    public double Grade { get; }
    public DateTime Date { get; }

    public GradeRecord(string subject, double grade, DateTime date)
    {
        Subject = subject ?? throw new ArgumentNullException(nameof(subject));
        if (grade < 0 || grade > 100)
            throw new ArgumentOutOfRangeException(nameof(grade), "Оцінка має бути від 0 до 100.");
        Grade = grade;
        Date = date;
    }

    public bool Equals(GradeRecord other)
    {
        return Subject.Equals(other.Subject, StringComparison.OrdinalIgnoreCase) &&
               Math.Abs(Grade - other.Grade) < 0.0001 &&
               Date == other.Date;
    }

    public override bool Equals(object obj)
    {
        return obj is GradeRecord other && Equals(other);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Subject.ToLowerInvariant(), Grade, Date);
    }

    public override string ToString()
    {
        return $"{Subject}: {Grade:F1} ({Date:dd.MM.yyyy})";
    }

    public static bool operator ==(GradeRecord left, GradeRecord right) => left.Equals(right);
    public static bool operator !=(GradeRecord left, GradeRecord right) => !left.Equals(right);
}
