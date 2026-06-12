using System;
using System.Diagnostics.CodeAnalysis;

namespace Praktuchna_7_Stepoviy.Models;

/// <summary>
/// Клас для іноземних студентів.
/// </summary>
public class ForeignStudent : Student
{
    public string CountryOfOrigin { get; set; } = string.Empty;
    public DateTime VisaExpiryDate { get; set; }

    [SetsRequiredMembers]
    public ForeignStudent() : base() { }

    [SetsRequiredMembers]
    public ForeignStudent(string fullName, string recordBookNumber, DateTime dateOfBirth,
                          string personalEmail, DateTime enrollmentDate, string country, DateTime visaExpiry)
        : base(fullName, recordBookNumber, dateOfBirth, personalEmail, enrollmentDate)
    {
        CountryOfOrigin = country;
        VisaExpiryDate = visaExpiry;
    }

    public override decimal CalculateScholarship()
    {
        if (Status != StudentStatus.Active) return 0m;
        return 1000m;
    }

    public override string GetInfo()
    {
        return base.GetInfo() + $", Країна: {CountryOfOrigin}, Віза до: {VisaExpiryDate:dd.MM.yyyy}";
    }

    public override object Clone()
    {
        var copy = (ForeignStudent)base.Clone();
        copy.CountryOfOrigin = CountryOfOrigin;
        copy.VisaExpiryDate = VisaExpiryDate;
        return copy;
    }
}
