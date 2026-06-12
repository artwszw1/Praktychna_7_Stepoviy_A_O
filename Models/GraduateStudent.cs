using System;
using System.Diagnostics.CodeAnalysis;

namespace Praktuchna_7_Stepoviy.Models;

/// <summary>
/// Запечатаний клас для аспірантів/магістрантів.
/// </summary>
public sealed class GraduateStudent : Student
{
    public string ScientificSupervisor { get; set; } = string.Empty;
    public string ThesisTitle { get; set; } = string.Empty;

    [SetsRequiredMembers]
    public GraduateStudent() : base() { }

    [SetsRequiredMembers]
    public GraduateStudent(string fullName, string recordBookNumber, DateTime dateOfBirth,
                           string personalEmail, DateTime enrollmentDate, string supervisor, string thesis)
        : base(fullName, recordBookNumber, dateOfBirth, personalEmail, enrollmentDate)
    {
        ScientificSupervisor = supervisor;
        ThesisTitle = thesis;
    }

    public override decimal CalculateScholarship()
    {
        if (Status != StudentStatus.Active) return 0m;
        return AverageGrade >= 90 ? 6000m : 4500m;
    }

    public override string GetInfo()
    {
        return base.GetInfo() + $", Керівник: {ScientificSupervisor}, Тема: \"{ThesisTitle}\"";
    }

    public override object Clone()
    {
        var copy = (GraduateStudent)base.Clone();
        copy.ScientificSupervisor = ScientificSupervisor;
        copy.ThesisTitle = ThesisTitle;
        return copy;
    }
}
