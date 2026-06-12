using Praktuchna_7_Stepoviy.Models;
using Praktuchna_7_Stepoviy.UI;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.InputEncoding = System.Text.Encoding.UTF8;

var group = new StudentGroup("КН-21", "Комп'ютерні науки", course: 2);

SeedDemoData(group);

var menu = new MenuHandler(group);
menu.Run();

static void SeedDemoData(StudentGroup group)
{
    var s1 = new Student("Петренко Марія Василівна", "23456789", new DateTime(2003, 11, 20), "maria@example.com", new DateTime(2022, 9, 1))
    {
        Notes = "активна старанна математика добре",
        CourseProgress = 75,
        StudyDuration = new StudyTime(25, 45)
    };
    s1.SetAverageGradeDirectly(78.0);
    s1.Grades.AddRange(new GradePoint[] { 7.8, 8.0, 7.5 });

    var s2 = new ExcellentStudent("Іванченко Олександр Петрович", "12345678", new DateTime(2003, 5, 15), "ivan@example.com", new DateTime(2022, 9, 1), 1500m)
    {
        Notes = "відмінник старанний математика програмування",
        CourseProgress = 95,
        StudyDuration = new StudyTime(40, 15)
    };
    s2.SetAverageGradeDirectly(94.5);
    s2.Grades.AddRange(new GradePoint[] { 9.5, 9.0, 9.6 });

    var s3 = new ForeignStudent("Карлос Едуардо Муньйос", "34567890", new DateTime(2002, 4, 12), "carlos@example.com", new DateTime(2023, 9, 1), "Бразилія", DateTime.Today.AddYears(2))
    {
        Notes = "мовний бар'єр футбол програмування",
        CourseProgress = 65,
        StudyDuration = new StudyTime(18, 30)
    };
    s3.SetAverageGradeDirectly(72.0);

    var s4 = new WorkingStudent("Коваленко Дмитро Андрійович", "45678901", new DateTime(2001, 3, 7), "dmytro@example.com", new DateTime(2021, 9, 1), "SoftServe", 24)
    {
        Notes = "проблема відставання програмування робота",
        CourseProgress = 50,
        StudyDuration = new StudyTime(15, 0)
    };
    s4.SetAverageGradeDirectly(62.0);

    var s5 = new GraduateStudent("Шевченко Анна Ігорівна", "56789012", new DateTime(1999, 8, 25), "anna@example.com", new DateTime(2024, 9, 1), "проф. Шевченко Т.Г.", "Оптимізація обробки великих даних")
    {
        Notes = "аспірантка дослідження математика",
        CourseProgress = 90,
        StudyDuration = new StudyTime(35, 30)
    };
    s5.SetAverageGradeDirectly(92.0);

    var s6 = new StudyTimeTrackedStudent("Бондаренко Сергій Олегович", "67890123", new DateTime(2004, 12, 10), "serhii@example.com", new DateTime(2023, 9, 1), 35, "доц. Кравченко О.В.")
    {
        Notes = "старанний проектна робота години",
        CourseProgress = 85,
        StudyDuration = new StudyTime(38, 0) 
    };
    s6.SetAverageGradeDirectly(82.5);

    group.AddMember(s1);
    group.AddMember(s2);
    group.AddMember(s3);
    group.AddMember(s4);
    group.AddMember(s5);
    group.AddMember(s6);

    s1.GradeJournal.AddGrade("Математика", 76);
    s1.GradeJournal.AddGrade("Програмування", 80);
    s1.GradeJournal.AddGrade("Фізика", 78);

    byte[] labs1 = { 75, 78, 82, 80, 75, 80, 73, 81, 77, 79 };
    for (int i = 0; i < labs1.Length; i++) s1.AddLabGrade(i, labs1[i]);
}

// Verified and polished polymorphism features.

// Verified and polished structures and performance tests.
