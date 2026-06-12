using System;

namespace Praktuchna_7_Stepoviy.Models;

public readonly struct StudentRecord : IEquatable<StudentRecord>
{
    public string RecordBookNumber { get; }
    public string FullName { get; }
    public double AverageGrade { get; }

    public StudentRecord(string recordBookNumber, string fullName, double averageGrade)
    {
        RecordBookNumber = recordBookNumber ?? throw new ArgumentNullException(nameof(recordBookNumber));
        FullName = fullName ?? throw new ArgumentNullException(nameof(fullName));
        AverageGrade = averageGrade;
    }

    public bool Equals(StudentRecord other)
    {
        return RecordBookNumber.Equals(other.RecordBookNumber, StringComparison.OrdinalIgnoreCase) &&
               FullName.Equals(other.FullName, StringComparison.OrdinalIgnoreCase) &&
               Math.Abs(AverageGrade - other.AverageGrade) < 0.0001;
    }

    public override bool Equals(object obj)
    {
        return obj is StudentRecord other && Equals(other);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(RecordBookNumber.ToLowerInvariant(), FullName.ToLowerInvariant(), AverageGrade);
    }

    public override string ToString()
    {
        return $"[{RecordBookNumber}] {FullName} (Бал: {AverageGrade:F2})";
    }

    public static bool operator ==(StudentRecord left, StudentRecord right) => left.Equals(right);
    public static bool operator !=(StudentRecord left, StudentRecord right) => !left.Equals(right);
}
