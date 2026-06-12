using System;
using System.Diagnostics.CodeAnalysis;

namespace Praktuchna_7_Stepoviy.Models;

/// <summary>
/// Клас для працюючих студентів.
/// </summary>
public class WorkingStudent : Student
{
    public string Company { get; set; } = string.Empty;
    public int WorkHoursPerWeek { get; set; }

    [SetsRequiredMembers]
    public WorkingStudent() : base() { }

    [SetsRequiredMembers]
    public WorkingStudent(string fullName, string recordBookNumber, DateTime dateOfBirth,
                          string personalEmail, DateTime enrollmentDate, string company, int workHours)
        : base(fullName, recordBookNumber, dateOfBirth, personalEmail, enrollmentDate)
    {
        Company = company;
        WorkHoursPerWeek = workHours;
    }

    public override decimal CalculateScholarship()
    {
        decimal baseScholarship = base.CalculateScholarship();
        if (baseScholarship == 0m) return 0m;
        return WorkHoursPerWeek > 20 ? baseScholarship * 0.5m : baseScholarship;
    }

    public override string GetInfo()
    {
        return base.GetInfo() + $", Робота: {Company} ({WorkHoursPerWeek} год/тиждень)";
    }

    public override object Clone()
    {
        var copy = (WorkingStudent)base.Clone();
        copy.Company = Company;
        copy.WorkHoursPerWeek = WorkHoursPerWeek;
        return copy;
    }
}
