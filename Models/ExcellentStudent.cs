using System;
using System.Diagnostics.CodeAnalysis;

namespace Praktuchna_7_Stepoviy.Models;

/// <summary>
/// Клас для відмінників.
/// </summary>
public class ExcellentStudent : Student
{
    public decimal PresidentialScholarshipBonus { get; set; } = 1500m;

    [SetsRequiredMembers]
    public ExcellentStudent() : base() { }

    [SetsRequiredMembers]
    public ExcellentStudent(string fullName, string recordBookNumber, DateTime dateOfBirth,
                            string personalEmail, DateTime enrollmentDate, decimal bonus = 1500m)
        : base(fullName, recordBookNumber, dateOfBirth, personalEmail, enrollmentDate)
    {
        PresidentialScholarshipBonus = bonus;
    }

    public override decimal CalculateScholarship()
    {
        decimal baseScholarship = base.CalculateScholarship();
        if (baseScholarship == 0m) return 0m;
        return baseScholarship + PresidentialScholarshipBonus;
    }

    public override string GetInfo()
    {
        return base.GetInfo() + $", Президентська надбавка: {PresidentialScholarshipBonus:C}";
    }

    public override object Clone()
    {
        var copy = (ExcellentStudent)base.Clone();
        copy.PresidentialScholarshipBonus = PresidentialScholarshipBonus;
        return copy;
    }
}
