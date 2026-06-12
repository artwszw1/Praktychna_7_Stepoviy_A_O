using System;
using System.Diagnostics.CodeAnalysis;

namespace Praktuchna_7_Stepoviy.Models;

/// <summary>
/// Варіант 10: Студент з відстеженням годин навчання (StudyTime).
/// </summary>
public class StudyTimeTrackedStudent : Student
{
    public int TargetStudyHours { get; set; } = 30;
    public string MentorName { get; set; } = string.Empty;

    [SetsRequiredMembers]
    public StudyTimeTrackedStudent() : base() { }

    [SetsRequiredMembers]
    public StudyTimeTrackedStudent(string fullName, string recordBookNumber, DateTime dateOfBirth,
                                   string personalEmail, DateTime enrollmentDate, int targetHours, string mentor)
        : base(fullName, recordBookNumber, dateOfBirth, personalEmail, enrollmentDate)
    {
        TargetStudyHours = targetHours;
        MentorName = mentor;
    }

    public override decimal CalculateScholarship()
    {
        decimal baseScholarship = base.CalculateScholarship();
        if (baseScholarship == 0m) return 0m;

        if (StudyDuration.Hours >= TargetStudyHours)
        {
            return baseScholarship + 800m;
        }
        return baseScholarship;
    }

    public override string GetInfo()
    {
        return base.GetInfo() + $", Ментор: {MentorName}, План годин: {TargetStudyHours} (Фактично: {StudyDuration.Hours} год.)";
    }

    public override object Clone()
    {
        var copy = (StudyTimeTrackedStudent)base.Clone();
        copy.TargetStudyHours = TargetStudyHours;
        copy.MentorName = MentorName;
        return copy;
    }
}
