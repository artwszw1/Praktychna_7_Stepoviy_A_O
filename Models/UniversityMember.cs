using System;

namespace Praktuchna_7_Stepoviy.Models;

/// <summary>
/// Абстрактний клас для представлення члена університету.
/// </summary>
public abstract class UniversityMember : Person
{
    public DateTime EnrollmentDate { get; set; } = DateTime.Today;

    protected UniversityMember() : base() { }

    protected UniversityMember(string fullName, DateTime dateOfBirth, string personalEmail, DateTime enrollmentDate)
        : base(fullName, dateOfBirth, personalEmail)
    {
        EnrollmentDate = enrollmentDate;
    }

    /// <summary>
    /// Розрахунок стипендії члена університету.
    /// </summary>
    public abstract decimal CalculateScholarship();

    /// <summary>
    /// Зарахування члена університету до закладу освіти.
    /// </summary>
    public virtual void Enroll()
    {
        EnrollmentDate = DateTime.Today;
    }

    public override string GetInfo()
    {
        return base.GetInfo() + $", Зараховано: {EnrollmentDate:dd.MM.yyyy}";
    }
}
