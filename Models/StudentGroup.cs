using System;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Linq;
using System.Collections.Generic;
using System.IO;
using Praktuchna_7_Stepoviy.Shapes;

namespace Praktuchna_7_Stepoviy.Models;

internal class MemberDto
{
    public string Type { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    public string PersonalEmail { get; set; } = string.Empty;
    public DateTime EnrollmentDate { get; set; }
    public string Notes { get; set; } = string.Empty;

    public string RecordBookNumber { get; set; } = string.Empty;
    public double AverageGrade { get; set; }
    public int CourseProgress { get; set; }
    public StudentStatus Status { get; set; }
    public Dictionary<string, double> Grades { get; set; } = new();
    public byte[] LabGrades { get; set; } = new byte[Student.LabCount];
    public int? AssignedRow { get; set; }
    public int? AssignedCol { get; set; }
    public int StudyHours { get; set; }
    public int StudyMinutes { get; set; }

    public decimal PresidentialScholarshipBonus { get; set; }
    public string CountryOfOrigin { get; set; } = string.Empty;
    public DateTime VisaExpiryDate { get; set; }
    public string Company { get; set; } = string.Empty;
    public int WorkHoursPerWeek { get; set; }
    public string ScientificSupervisor { get; set; } = string.Empty;
    public string ThesisTitle { get; set; } = string.Empty;
    public int TargetStudyHours { get; set; }
    public string MentorName { get; set; } = string.Empty;
}

internal class GroupDto5
{
    public string GroupName { get; set; } = string.Empty;
    public string Specialty { get; set; } = string.Empty;
    public int Course { get; set; }
    public List<MemberDto> Members { get; set; } = new();
}

public class StudentGroup
{
    private readonly List<UniversityMember> _members = new();

    public string GroupName { get; set; }
    public string Specialty { get; set; }
    public int Course { get; set; }
    public int GroupSize => _members.Count;
    public double AverageGroupGrade =>
        _members.OfType<Student>().Count() == 0 ? 0 : Math.Round(_members.OfType<Student>().Average(s => s.AverageGrade), 2);

    public StudentGroup(string groupName, string specialty, int course)
    {
        if (string.IsNullOrWhiteSpace(groupName))
            throw new ArgumentException("Назва групи не може бути порожньою.");
        if (course is < 1 or > 6)
            throw new ArgumentOutOfRangeException(nameof(course), "Курс від 1 до 6.");
        GroupName = groupName;
        Specialty = specialty;
        Course = course;
    }

    public void AddMember(UniversityMember member)
    {
        ArgumentNullException.ThrowIfNull(member);
        if (member is Student s)
        {
            if (_members.OfType<Student>().Any(x => x.RecordBookNumber == s.RecordBookNumber))
                throw new InvalidOperationException($"Студент з номером залікової '{s.RecordBookNumber}' вже є в групі.");
        }
        _members.Add(member);
    }

    public void AddStudent(Student s) => AddMember(s);

    public bool RemoveStudent(string recordBook)
    {
        var s = FindStudent(recordBook);
        if (s == null) return false;
        _members.Remove(s);
        return true;
    }

    public Student? FindStudent(string recordBook)
        => _members.OfType<Student>().FirstOrDefault(s => s.RecordBookNumber == recordBook);

    public List<Student> FindStudentByName(string namePart)
        => _members.OfType<Student>()
            .Where(s => s.FullName.Contains(namePart, StringComparison.OrdinalIgnoreCase))
            .ToList();

    public List<Student> GetExcellentStudents()
        => _members.OfType<Student>().Where(s => s.IsExcellent()).OrderByDescending(s => s.AverageGrade).ToList();

    public List<Student> GetFailingStudents()
        => _members.OfType<Student>().Where(s => s.IsFailing()).OrderBy(s => s.AverageGrade).ToList();

    public List<Student> GetStudentsByStatus(StudentStatus status)
        => _members.OfType<Student>().Where(s => s.Status == status).ToList();

    public List<Student> GetAllStudents() => _members.OfType<Student>().ToList();

    public List<UniversityMember> GetAllMembers() => new(_members);

    public List<T> GetMembersByType<T>()
        => _members.OfType<T>().ToList();

    public decimal GetTotalScholarship()
        => _members.Sum(m => m.CalculateScholarship());

    public double GetTotalAreaOfAllShapes()
    {
        double totalArea = 0;
        foreach (var s in _members.OfType<Student>())
        {
            foreach (var shape in s.Shapes)
            {
                totalArea += shape.CalculateArea();
            }
        }
        return totalArea;
    }

    public void DrawAllShapes()
    {
        Console.WriteLine("=== Малювання всіх фігур членів групи ===");
        foreach (var s in _members.OfType<Student>())
        {
            if (s.Shapes.Count > 0)
            {
                Console.WriteLine($"Студент: {s.FullName}");
                foreach (var shape in s.Shapes)
                {
                    if (shape is IDrawable drawable)
                    {
                        drawable.Draw();
                        Console.WriteLine();
                    }
                }
            }
        }
    }

    public void ResizeAllShapes(double factor)
    {
        foreach (var s in _members.OfType<Student>())
        {
            foreach (var shape in s.Shapes)
            {
                if (shape is IResizable resizable)
                {
                    resizable.Resize(factor);
                }
            }
        }
    }

    public string SearchByNameFragment(string fragment)
    {
        if (string.IsNullOrWhiteSpace(fragment))
            return "Фрагмент пошуку не може бути порожнім.";

        var results = FindStudentByName(fragment);
        var sb = new StringBuilder();
        sb.AppendLine($"Пошук за фрагментом «{fragment}» — знайдено {results.Count}:");
        sb.AppendLine(new string('-', 60));

        if (results.Count == 0)
        {
            sb.AppendLine("Нічого не знайдено.");
        }
        else
        {
            foreach (var s in results)
                sb.AppendLine($"  {s.RecordBookNumber,-10} {s.FullName,-32} {s.AverageGrade,6:F2}  {s.GetStatusDisplay()} ({s.GetType().Name})");
        }
        return sb.ToString();
    }

    public string ExportToCsv()
    {
        var sb = new StringBuilder();
        sb.AppendLine("Тип,ПІБ,Залікова,ДатаНародження,Email,Дата зарахування,Статус,СерБал,Нотатки");

        foreach (var m in _members)
        {
            string Esc(string v) => v.Contains(',') || v.Contains('"')
                ? $"\"{v.Replace("\"", "\"\"")}\""
                : v;

            var s = m as Student;
            sb.Append(m.GetType().Name).Append(',');
            sb.Append(Esc(m.FullName)).Append(',');
            sb.Append(s != null ? s.RecordBookNumber : "").Append(',');
            sb.Append(m.DateOfBirth.ToString("dd.MM.yyyy")).Append(',');
            sb.Append(Esc(m.PersonalEmail)).Append(',');
            sb.Append(m.EnrollmentDate.ToString("dd.MM.yyyy")).Append(',');
            sb.Append(s != null ? s.GetStatusDisplay() : "Активний").Append(',');
            sb.Append(s != null ? s.AverageGrade.ToString("F2") : "0.00").Append(',');
            sb.AppendLine(Esc(m.Notes));
        }
        return sb.ToString();
    }

    public (int added, int skipped, List<string> errors) ImportStudentsFromText(string rawText)
    {
        int added = 0, skipped = 0;
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(rawText))
        {
            errors.Add("Текст для імпорту порожній.");
            return (added, skipped, errors);
        }

        var lines = rawText.Split('\n', StringSplitOptions.RemoveEmptyEntries);
        foreach (var rawLine in lines)
        {
            string line = rawLine.Trim();
            if (line.StartsWith('#') || string.IsNullOrWhiteSpace(line)) continue;

            var parts = line.Split(';');
            if (parts.Length < 6)
            {
                errors.Add($"Рядок '{line}' — недостатньо полів (потрібно мінімум 6).");
                skipped++;
                continue;
            }

            try
            {
                if (!DateTime.TryParseExact(parts[2].Trim(), "dd.MM.yyyy",
                    System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.None, out DateTime dob))
                {
                    errors.Add($"Невірна дата народження у рядку: '{line}'.");
                    skipped++;
                    continue;
                }

                if (!DateTime.TryParseExact(parts[4].Trim(), "dd.MM.yyyy",
                    System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.None, out DateTime enroll))
                    enroll = DateTime.Today;

                if (!double.TryParse(parts[5].Trim(),
                    System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture, out double grade))
                    grade = 0;

                string notes = parts.Length > 6 ? parts[6].Trim() : string.Empty;

                var student = new Student(parts[0].Trim(), parts[1].Trim(), dob,
                                           parts[3].Trim(), enroll) { Notes = notes };
                student.SetAverageGradeDirectly(grade);
                AddMember(student);
                added++;
            }
            catch (Exception ex)
            {
                errors.Add($"Помилка у рядку '{line}': {ex.Message}");
                skipped++;
            }
        }
        return (added, skipped, errors);
    }

    public void PrintStatistics()
    {
        var sb = new StringBuilder();
        sb.AppendLine("╔══════════════════════════════════════════════════════╗");
        sb.AppendLine($"║  СТАТИСТИКА ГРУПИ: {GroupName,-35}║");
        sb.AppendLine("╠══════════════════════════════════════════════════════╣");
        sb.AppendLine($"║  Спеціальність : {Specialty,-38}║");
        sb.AppendLine($"║  Курс          : {Course,-38}║");
        sb.AppendLine($"║  Членів групи  : {GroupSize,-38}║");
        sb.AppendLine($"║  Студентів     : {GetAllStudents().Count,-38}║");
        sb.AppendLine($"║  Сер. бал      : {AverageGroupGrade,-38:F2}║");
        sb.AppendLine($"║  Відмінників   : {GetExcellentStudents().Count,-38}║");
        sb.AppendLine($"║  Невстигаючих  : {GetFailingStudents().Count,-38}║");
        sb.AppendLine($"║  Заг. стипендія: {GetTotalScholarship(),-34:C}║");
        sb.AppendLine("╚══════════════════════════════════════════════════════╝");
        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.Write(sb.ToString());
        Console.ResetColor();
    }

    private static readonly JsonSerializerOptions _json = new()
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() }
    };

    public void SaveToFile(string filePath)
    {
        var dto = new GroupDto5
        {
            GroupName = GroupName,
            Specialty = Specialty,
            Course = Course,
            Members = _members.Select(m => {
                var d = new MemberDto
                {
                    Type = m.GetType().Name,
                    FullName = m.FullName,
                    DateOfBirth = m.DateOfBirth,
                    PersonalEmail = m.PersonalEmail,
                    EnrollmentDate = m.EnrollmentDate,
                    Notes = m.Notes
                };

                if (m is Student s)
                {
                    d.RecordBookNumber = s.RecordBookNumber;
                    d.AverageGrade = s.AverageGrade;
                    d.CourseProgress = s.CourseProgress;
                    d.Status = s.Status;
                    d.Grades = s.GradeJournal.GetGradesDictionary();
                    d.LabGrades = s.GetLabGrades();
                    d.AssignedRow = s.AssignedRow;
                    d.AssignedCol = s.AssignedCol;
                    d.StudyHours = s.StudyDuration.Hours;
                    d.StudyMinutes = s.StudyDuration.Minutes;
                }

                if (m is ExcellentStudent es)
                {
                    d.PresidentialScholarshipBonus = es.PresidentialScholarshipBonus;
                }
                else if (m is ForeignStudent fs)
                {
                    d.CountryOfOrigin = fs.CountryOfOrigin;
                    d.VisaExpiryDate = fs.VisaExpiryDate;
                }
                else if (m is WorkingStudent ws)
                {
                    d.Company = ws.Company;
                    d.WorkHoursPerWeek = ws.WorkHoursPerWeek;
                }
                else if (m is GraduateStudent gs)
                {
                    d.ScientificSupervisor = gs.ScientificSupervisor;
                    d.ThesisTitle = gs.ThesisTitle;
                }
                else if (m is StudyTimeTrackedStudent st)
                {
                    d.TargetStudyHours = st.TargetStudyHours;
                    d.MentorName = st.MentorName;
                }

                return d;
            }).ToList()
        };
        File.WriteAllText(filePath, JsonSerializer.Serialize(dto, _json));
    }

    public void LoadFromFile(string filePath)
    {
        if (!File.Exists(filePath))
            throw new FileNotFoundException($"Файл '{filePath}' не знайдено.");

        var dto = JsonSerializer.Deserialize<GroupDto5>(File.ReadAllText(filePath), _json)
                  ?? throw new InvalidDataException("Невірний формат файлу.");

        GroupName = dto.GroupName;
        Specialty = dto.Specialty;
        Course = dto.Course;
        _members.Clear();

        foreach (var d in dto.Members)
        {
            UniversityMember m = d.Type switch
            {
                "ExcellentStudent" => new ExcellentStudent { PresidentialScholarshipBonus = d.PresidentialScholarshipBonus },
                "ForeignStudent" => new ForeignStudent { CountryOfOrigin = d.CountryOfOrigin, VisaExpiryDate = d.VisaExpiryDate },
                "WorkingStudent" => new WorkingStudent { Company = d.Company, WorkHoursPerWeek = d.WorkHoursPerWeek },
                "GraduateStudent" => new GraduateStudent { ScientificSupervisor = d.ScientificSupervisor, ThesisTitle = d.ThesisTitle },
                "StudyTimeTrackedStudent" => new StudyTimeTrackedStudent { TargetStudyHours = d.TargetStudyHours, MentorName = d.MentorName },
                "Student" => new Student(),
                _ => new Student()
            };

            m.FullName = d.FullName;
            m.DateOfBirth = d.DateOfBirth;
            m.PersonalEmail = d.PersonalEmail;
            m.EnrollmentDate = d.EnrollmentDate;
            m.Notes = d.Notes;

            if (m is Student s)
            {
                s.RecordBookNumber = d.RecordBookNumber;
                s.SetAverageGradeDirectly(d.AverageGrade);
                s.CourseProgress = d.CourseProgress;
                s.Status = d.Status;
                s.StudyDuration = new StudyTime(d.StudyHours, d.StudyMinutes);
                if (d.Grades.Count > 0) s.GradeJournal.LoadFromDictionary(d.Grades);
                for (int i = 0; i < Math.Min(d.LabGrades.Length, Student.LabCount); i++)
                    s.AddLabGrade(i, d.LabGrades[i]);
                s.AssignedRow = d.AssignedRow;
                s.AssignedCol = d.AssignedCol;
            }

            _members.Add(m);
        }
    }

    public static StudentGroup operator +(StudentGroup g1, StudentGroup g2)
    {
        if (g1 == null || g2 == null) throw new ArgumentNullException();
        string name = $"{g1.GroupName}+{g2.GroupName}";
        if (name.Length > 25) name = "Об'єднана";
        var merged = new StudentGroup(name, g1.Specialty, g1.Course);

        foreach (var m in g1._members)
        {
            if (m is Student s)
                merged.AddMember((Student)s.Clone());
        }

        foreach (var m in g2._members)
        {
            if (m is Student s)
            {
                if (!merged.GetAllStudents().Any(x => x.RecordBookNumber == s.RecordBookNumber))
                    merged.AddMember((Student)s.Clone());
            }
        }

        return merged;
    }

    public Student? BestStudent()
    {
        var students = GetAllStudents();
        if (students.Count == 0) return null;
        Student best = students[0];
        for (int i = 1; i < students.Count; i++)
        {
            if (students[i] > best)
                best = students[i];
        }
        return best;
    }

    public StudentGroup MergeGroups(StudentGroup other)
    {
        return this + other;
    }

    public StudentRecord[] GetStudentRecords()
    {
        return GetAllStudents().Select(s => s.ToRecord()).ToArray();
    }

    public StudentRecord? FindRecordOptimized(string recordBook)
    {
        var records = GetStudentRecords();
        for (int i = 0; i < records.Length; i++)
        {
            if (records[i].RecordBookNumber.Equals(recordBook, StringComparison.OrdinalIgnoreCase))
                return records[i];
        }
        return null;
    }
}
