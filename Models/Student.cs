// Praktuchna Robota 5 - Cleaned up and finalized
using System;
using System.Diagnostics.CodeAnalysis;
using System.Text;
using System.Text.RegularExpressions;
using System.Text.Json.Serialization;
using Praktuchna_7_Stepoviy.Shapes;

namespace Praktuchna_7_Stepoviy.Models;

/// <summary>
/// Статус студента.
/// </summary>
public enum StudentStatus
{
    Active,
    AcademicLeave,
    Expelled,
    Graduated
}

/// <summary>
/// Клас Student, що успадковує UniversityMember.
/// </summary>
public class Student : UniversityMember, ICloneable
{
    public const int LabCount = 10;

    private string _recordBookNumber = string.Empty;
    private double _averageGrade;

    // === одновимірний масив оцінок за лаби ===
    private readonly byte[] _labGrades = new byte[LabCount];
    private int _labGradesCount;

    // === прив'язка до порту ===
    public int? AssignedRow { get; set; }
    public int? AssignedCol { get; set; }
    public bool HasPort => AssignedRow.HasValue && AssignedCol.HasValue;
    public Point? PhysicalSeat { get; set; }

    public StudentRecord ToRecord() => new StudentRecord(RecordBookNumber, FullName, AverageGrade);

    // ── Властивості ──────────────────────────────────────────────────────

    public required string RecordBookNumber
    {
        get => _recordBookNumber;
        set
        {
            if (!Regex.IsMatch(value ?? "", @"^\d{8}$"))
                throw new ArgumentException("Номер залікової має бути 8-значним числом.");
            _recordBookNumber = value!;
        }
    }

    public double AverageGrade
    {
        get
        {
            if (Grades.Count > 0)
                return Math.Round(Grades.Average(g => g.Value) * 10.0, 2);
            return _averageGrade;
        }
        private set
        {
            if (value < 0 || value > 100)
                throw new ArgumentOutOfRangeException(nameof(value), "Середній бал від 0 до 100.");
            _averageGrade = Math.Round(value, 2);
        }
    }

    private int _courseProgress;
    public int CourseProgress
    {
        get => _courseProgress;
        set
        {
            if (value < 0 || value > 100)
                throw new ArgumentOutOfRangeException(nameof(value), "Прогрес має бути від 0 до 100.");
            _courseProgress = value;
        }
    }

    public List<GradePoint> Grades { get; } = new();
    public StudyTime StudyDuration { get; set; } = new();
    public List<Shape> Shapes { get; } = new();

    public StudentStatus Status { get; set; } = StudentStatus.Active;
    public GradeJournal GradeJournal { get; } = new GradeJournal();

    // ── Конструктори ─────────────────────────────────────────────────────

    [JsonConstructor, SetsRequiredMembers]
#pragma warning disable CS8618
    public Student() { }
#pragma warning restore CS8618

    [SetsRequiredMembers]
    public Student(string fullName, string recordBookNumber, DateTime dateOfBirth,
                   string personalEmail, DateTime enrollmentDate)
        : base(fullName, dateOfBirth, personalEmail, enrollmentDate)
    {
        RecordBookNumber = recordBookNumber;
    }

    // ── Перевизначені методи UniversityMember ────────────────────────────

    public override decimal CalculateScholarship()
    {
        if (Status != StudentStatus.Active)
            return 0m;

        if (AverageGrade >= 90)
            return 3000m;
        if (AverageGrade >= 60)
            return 2000m;

        return 0m;
    }

    public override void Enroll()
    {
        base.Enroll();
        Status = StudentStatus.Active;
    }

    public override string GetInfo()
    {
        return base.GetInfo() + $", Залікова: {RecordBookNumber}, Сер. бал: {AverageGrade:F2}, Статус: {GetStatusDisplay()}";
    }

    // ── Методи бізнес-логіки ─────────────────────────────────────────────

    public void SetAverageGradeDirectly(double grade) => AverageGrade = grade;
    public bool IsExcellent() => AverageGrade >= 90;
    public bool IsFailing() => AverageGrade < 60 && AverageGrade > 0;

    public int GetYearsToGraduation()
    {
        const int Years = 4;
        int left = EnrollmentDate.AddYears(Years).Year - DateTime.Today.Year;
        return Math.Max(0, left);
    }

    public string GetStatusDisplay() => Status switch
    {
        StudentStatus.Active => "Активний",
        StudentStatus.AcademicLeave => "Академічна відпустка",
        StudentStatus.Expelled => "Відрахований",
        StudentStatus.Graduated => "Випускник",
        _ => Status.ToString()
    };

    public void UpdateAverageGrade(double grade)
    {
        AverageGrade = GradeJournal.HasGrades
            ? GradeJournal.RecalculateAverage()
            : grade;
    }

    // ── Лабораторні оцінки ─────────────────────────────────────────────────

    public void AddLabGrade(int labNumber, byte grade)
    {
        if (labNumber < 0 || labNumber >= LabCount)
            throw new IndexOutOfRangeException($"Номер лабораторної від 0 до {LabCount - 1}.");
        if (grade > 100)
            throw new ArgumentOutOfRangeException(nameof(grade), "Оцінка від 0 до 100.");
        _labGrades[labNumber] = grade;
        if (labNumber >= _labGradesCount) _labGradesCount = labNumber + 1;
    }

    public double GetAverageLabGrade()
    {
        if (_labGradesCount == 0) return 0;
        double sum = 0;
        for (int i = 0; i < _labGradesCount; i++) sum += _labGrades[i];
        return Math.Round(sum / _labGradesCount, 2);
    }

    public byte[] GetSortedLabGrades()
    {
        byte[] copy = (byte[])_labGrades.Clone();
        Array.Sort(copy);
        return copy;
    }

    public byte[] GetLabGrades() => (byte[])_labGrades.Clone();

    // ── Форматоване виведення та пошук ─────────────────────────────────────

    public string GetFormattedInfo(bool detailed = false)
    {
        var sb = new StringBuilder();
        sb.AppendLine("╔══════════════════════════════════════════════════════╗");
        sb.AppendLine($"║  СТУДЕНТ: {FullName,-44}║");
        sb.AppendLine("╠══════════════════════════════════════════════════════╣");
        sb.AppendLine($"║  Залікова  : {RecordBookNumber,-41}║");
        sb.AppendLine($"║  Вік       : {Age} р.{"",38}║");
        sb.AppendLine($"║  Статус    : {GetStatusDisplay(),-41}║");
        sb.AppendLine($"║  Сер. бал  : {AverageGrade,-41}║");
        sb.AppendLine($"║  Прогрес   : {CourseProgress + "%",-41}║");
        sb.AppendLine($"║  Час навч. : {StudyDuration.ToString(),-41}║");
        sb.AppendLine($"║  Стипендія : {CalculateScholarship(),-34:C}║");

        if (detailed)
        {
            if (Grades.Count > 0)
            {
                sb.AppendLine("╠══════════════════════════════════════════════════════╣");
                sb.AppendLine($"║  Оцінки GP : {string.Join(", ", Grades),-41}║");
            }
            sb.AppendLine("╠══════════════════════════════════════════════════════╣");
            sb.AppendLine($"║  Email     : {PersonalEmail,-41}║");
            sb.AppendLine($"║  Дата нар. : {DateOfBirth:dd.MM.yyyy,-41}║");
            sb.AppendLine($"║  Зараховано: {EnrollmentDate:dd.MM.yyyy,-41}║");

            // Лабораторні
            sb.Append("║  Лаби      : ");
            for (int i = 0; i < LabCount; i++)
                sb.Append($"Л{i + 1}={_labGrades[i],3} ");
            sb.AppendLine("║");
            sb.AppendLine($"║  Сер.(лаб) : {GetAverageLabGrade(),-41}║");

            // Нотатки
            if (!string.IsNullOrWhiteSpace(Notes))
                sb.AppendLine($"║  Нотатки   : {Notes,-41}║");

            // Предмети з журналу
            if (GradeJournal.HasGrades)
            {
                sb.AppendLine("╠══════════════════════════════════════════════════════╣");
                sb.AppendLine("║  Оцінки по предметах:                                ║");
                foreach (var (subj, grade) in GradeJournal.GetGrades())
                    sb.AppendLine($"║    {subj,-28} {grade,6:F2}{"",14}║");
            }
        }

        sb.AppendLine("╚══════════════════════════════════════════════════════╝");
        return sb.ToString();
    }

    public bool ContainsKeyword(string keyword)
    {
        if (string.IsNullOrWhiteSpace(keyword)) return false;
        return FullName.Contains(keyword, StringComparison.OrdinalIgnoreCase)
            || PersonalEmail.Contains(keyword, StringComparison.OrdinalIgnoreCase)
            || Notes.Contains(keyword, StringComparison.OrdinalIgnoreCase)
            || RecordBookNumber.Contains(keyword, StringComparison.OrdinalIgnoreCase);
    }

    public void ShowDetailedInfo()
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.Write(GetFormattedInfo(detailed: true));
        Console.ResetColor();
    }

    // ── ICloneable ───────────────────────────────────────────────────────

    public virtual object Clone()
    {
        var copy = new Student
        {
            FullName = FullName,
            RecordBookNumber = RecordBookNumber,
            DateOfBirth = DateOfBirth,
            PersonalEmail = PersonalEmail,
            Status = Status,
            Notes = Notes,
            AssignedRow = AssignedRow,
            AssignedCol = AssignedCol
        };
        copy.SetAverageGradeDirectly(AverageGrade);
        for (int i = 0; i < LabCount; i++) copy._labGrades[i] = _labGrades[i];
        copy._labGradesCount = _labGradesCount;
        return copy;
    }

    // ── Перевантаження операторів ─────────────────────────────────────────

    public static bool operator >(Student s1, Student s2)
    {
        if (s1 == null || s2 == null) throw new ArgumentNullException();
        if (Math.Abs(s1.AverageGrade - s2.AverageGrade) > 0.0001)
            return s1.AverageGrade > s2.AverageGrade;
        return s1.CourseProgress > s2.CourseProgress;
    }

    public static bool operator <(Student s1, Student s2)
    {
        if (s1 == null || s2 == null) throw new ArgumentNullException();
        if (Math.Abs(s1.AverageGrade - s2.AverageGrade) > 0.0001)
            return s1.AverageGrade < s2.AverageGrade;
        return s1.CourseProgress < s2.CourseProgress;
    }

    public static bool operator >=(Student s1, Student s2) => !(s1 < s2);
    public static bool operator <=(Student s1, Student s2) => !(s1 > s2);

    public static bool operator ==(Student s1, Student s2)
    {
        if (ReferenceEquals(s1, s2)) return true;
        if (s1 is null || s2 is null) return false;
        return Math.Abs(s1.AverageGrade - s2.AverageGrade) < 0.0001 && s1.CourseProgress == s2.CourseProgress;
    }

    public static bool operator !=(Student s1, Student s2) => !(s1 == s2);

    public static Student operator +(Student s1, Student s2)
    {
        if (s1 == null || s2 == null) throw new ArgumentNullException();

        string newRb = s1.RecordBookNumber.Substring(0, 4) + s2.RecordBookNumber.Substring(4, 4);
        string teamName = $"{s1.FullName.Split(' ')[0]} {s2.FullName.Split(' ')[0]} Команда";

        var team = new Student(
            teamName,
            newRb,
            s1.DateOfBirth < s2.DateOfBirth ? s1.DateOfBirth : s2.DateOfBirth,
            s1.PersonalEmail,
            s1.EnrollmentDate < s2.EnrollmentDate ? s1.EnrollmentDate : s2.EnrollmentDate
        )
        {
            CourseProgress = (s1.CourseProgress + s2.CourseProgress) / 2,
            Status = StudentStatus.Active,
            Notes = $"Команда створена з {s1.FullName} та {s2.FullName}"
        };

        team.Grades.AddRange(s1.Grades);
        team.Grades.AddRange(s2.Grades);

        if (s1.Grades.Count == 0 && s2.Grades.Count == 0)
        {
            team.SetAverageGradeDirectly((s1.AverageGrade + s2.AverageGrade) / 2.0);
        }

        return team;
    }

    public override bool Equals(object obj)
    {
        if (obj is Student s) return this == s;
        return false;
    }

    public override int GetHashCode() => HashCode.Combine(RecordBookNumber, AverageGrade, CourseProgress);

    public override string ToString() =>
        $"{RecordBookNumber,-10} {FullName,-32} {AverageGrade,6:F2}  {CourseProgress,3}%  {GetStatusDisplay()}";
}
