using System;
using System.Text;
using System.Linq;
using System.Collections.Generic;
using System.IO;

using Praktuchna_7_Stepoviy.Models;
using Praktuchna_7_Stepoviy.Services;
using Praktuchna_7_Stepoviy.Shapes;

namespace Praktuchna_7_Stepoviy.UI;

/// <summary>
/// Консольне меню ПР №6 — Поліморфізм та інтерфейси.
/// </summary>
public class MenuHandler
{
    private readonly StudentGroup _group;
    private readonly TextProcessor _processor;
    private readonly AdvancedLogger _logger;
    private readonly WordFrequencyAnalyzer _wfa;
    private const string SaveFile = "group_data_pr6.json";

    public MenuHandler(StudentGroup group)
    {
        _group = group;
        _processor = new TextProcessor();
        _logger = new AdvancedLogger();
        _wfa = new WordFrequencyAnalyzer();
        _logger.Info("Система запущена (ПР №6 — Поліморфізм).");
    }

    public void Run()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        while (true)
        {
            PrintHeader();
            PrintMenu();
            string choice = Console.ReadLine()?.Trim() ?? "";
            Console.WriteLine();

            try
            {
                switch (choice)
                {
                    case "1": AddRegularStudent(); break;
                    case "2": RemoveStudent(); break;
                    case "3": ListAllStudents(); break;
                    case "4": SearchStudent(); break;
                    case "5": EditStudent(); break;
                    case "6": ShowExcellentAndFailing(); break;
                    case "7": _group.PrintStatistics(); Pause(); break;
                    case "8": SaveData(); break;
                    case "9": LoadData(); break;
                    case "10": SearchByFragment(); break;
                    case "11": GenerateGroupReport(); break;
                    case "12": NormalizeNotes(); break;
                    case "13": CheckPalindromes(); break;
                    case "14": ExportToCsv(); break;
                    case "15": ImportFromText(); break;
                    case "16": ShowLogs(); break;
                    case "17": PerformanceTest(); break;
                    case "18": TextTools(); break;
                    case "19": CompareStudents(); break;
                    case "20": MergeGroups(); break;
                    case "21": DemoVector(); break;
                    case "22": DemoGradePoint(); break;
                    case "23": FindBestStudent(); break;
                    case "24": TestAllOperators(); break;
                    case "25": AddRegularStudent(); break; 
                    case "26": AddSpecializedStudent(); break; 
                    case "27": ListAllMembers(); break; 
                    case "28": CalculateAllScholarships(); break; 
                    case "29": ShowSpecificTypeMembers(); break; 
                    case "30": TestHierarchyAndBaseOverride(); break; 
                    case "31": AddShapeToStudent(); break;
                    case "32": ListStudentShapes(); break;
                    case "33": DrawGroupShapes(); break;
                    case "34": ResizeGroupShapes(); break;
                    case "35": ShowTotalAreaOfGroupShapes(); break;
                    case "36": TestShapeInterfaces(); break;
                    case "37": DemoDynamicBinding(); break;
                    case "38": DemoStudyTime(); break;
                    case "39": WordFrequencyMenu(); break;
                    case "40": DemoPointStruct(); break;
                    case "41": DemoComplexNumberStruct(); break;
                    case "42": DemoOptimizedSearchAndMapping(); break;
                    case "43": RunPerformanceComparison(); break;
                    case "0":
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("  До побачення!");
                        Console.ResetColor();
                        return;
                    default:
                        Warn("  Невідома команда.");
                        break;
                }
            }
            catch (Exception ex)
            {
                _logger.Error($"Виняток у меню [{choice}]: {ex.Message}");
                Warn($"  Помилка: {ex.Message}");
                Pause();
            }
        }
    }

    private void PrintHeader()
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.DarkCyan;
        var sb = new StringBuilder();
        sb.AppendLine("╔═══════════════════════════════════════════════════════════════════╗");
        sb.AppendLine("║   СИСТЕМА УПРАВЛІННЯ ГРУПОЮ — СТРУКТУРИ ТА ОПТИМІЗАЦІЯ (ПР №7)  ║");
        sb.AppendLine($"║  Група: {_group.GroupName,-12} Курс:{_group.Course}  Членів:{_group.GroupSize,-4}  Логів:{_logger.EntryCount,-4}║");
        sb.AppendLine("╚═══════════════════════════════════════════════════════════════════╝");
        Console.Write(sb.ToString());
        Console.ResetColor();
    }

    private void PrintMenu()
    {
        Console.ForegroundColor = ConsoleColor.White;
        var sb = new StringBuilder();
        sb.AppendLine();
        sb.AppendLine("   1  — Додати студента (загальний)");
        sb.AppendLine("   2  — Видалити студента");
        sb.AppendLine("   3  — Вивести всіх студентів");
        sb.AppendLine("   4  — Пошук студента (ПІБ / залікова)");
        sb.AppendLine("   5  — Редагування даних студента");
        sb.AppendLine("   6  — Відмінники / невстигаючі");
        sb.AppendLine("   7  — Статистика групи");
        sb.AppendLine("   8  — Зберегти дані (JSON)");
        sb.AppendLine("   9  — Завантажити дані (JSON)");
        sb.AppendLine();
        sb.AppendLine("  ═══ РОБОТА З ТЕКСТОМ ТА ЗВІТАМИ (ПР №3) ═══");
        sb.AppendLine("  10  — Пошук за фрагментом ПІБ");
        sb.AppendLine("  11  — Згенерувати повний звіт групи");
        sb.AppendLine("  12  — Нормалізувати нотатки всіх студентів");
        sb.AppendLine("  13  — Перевірити паліндроми в нотатках");
        sb.AppendLine("  14  — Експорт групи у CSV");
        sb.AppendLine("  15  — Імпорт студентів з тексту");
        sb.AppendLine("  16  — Переглянути логи системи");
        sb.AppendLine("  17  — Порівняти string vs StringBuilder");
        sb.AppendLine("  18  — Загальна обробка тексту");
        sb.AppendLine();
        sb.AppendLine("  ═══ ПЕРЕВАНТАЖЕННЯ ОПЕРАТОРІВ (ПР №4) ═══");
        sb.AppendLine("  19  — Порівняти двох студентів (>, <, ==)");
        sb.AppendLine("  20  — Об’єднати дві групи (опер. +)");
        sb.AppendLine("  21  — Демонстрація класу Vector");
        sb.AppendLine("  22  — Демонстрація класу GradePoint");
        sb.AppendLine("  23  — Знайти найкращого студента");
        sb.AppendLine("  24  — Тестування зв'язки операторів");
        sb.AppendLine();
        sb.AppendLine("  ═══ НАСЛІДУВАННЯ ТА ПОЛІМОРФІЗМ (ПР №5) ═══");
        sb.AppendLine("  25  — Додати звичайного студента");
        sb.AppendLine("  26  — Додати спец. студента (Відмінник/Іноземний/Працюючий/Аспірант/Відстежуваний)");
        sb.AppendLine("  27  — Вивести всіх членів університету (поліморфізм)");
        sb.AppendLine("  28  — Розрахувати стипендії для всіх членів");
        sb.AppendLine("  29  — Показати інформацію про конкретний тип");
        sb.AppendLine("  30  — Тестування ієрархії та base/override");
        sb.AppendLine();
        sb.AppendLine("  ═══ ПОЛІМОРФІЗМ ТА ІНТЕРФЕЙСИ (ПР №6) ═══");
        sb.AppendLine("  31  — Додати фігуру до студента (Circle, Rectangle, Triangle, Square)");
        sb.AppendLine("  32  — Показати фігури студента");
        sb.AppendLine("  33  — Намалювати всі фігури студентів групи (ASCII)");
        sb.AppendLine("  34  — Змінити розмір фігур студентів групи");
        sb.AppendLine("  35  — Показати загальну площу всіх фігур групи");
        sb.AppendLine("  36  — Тестування інтерфейсів фігур (IPrintable, IResizable, IDrawable)");
        sb.AppendLine("  37  — Демонстрація динамічного зв'язування (Late Binding)");
        sb.AppendLine();
        sb.AppendLine("  ═══ СТРУКТУРИ ТА ОПТИМІЗАЦІЯ (ПР №7) ═══");
        sb.AppendLine("  40  — Демонстрація структури Point (2D координати)");
        sb.AppendLine("  41  — Демонстрація структури ComplexNumber (комплексні числа)");
        sb.AppendLine("  42  — Мапування та оптимізований пошук (StudentRecord)");
        sb.AppendLine("  43  — Тест продуктивності: Класи vs Структури (швидкість та пам'ять)");
        sb.AppendLine();
        sb.AppendLine("  ═══ ІНШЕ ═══");
        sb.AppendLine("  38  — Тривалість навчання [Варіант 10] (StudyTime)");
        sb.AppendLine("  39  — Аналіз частоти слів [ПР №3 Варіант 10]");
        sb.AppendLine("   0  — Вийти");
        Console.Write(sb.ToString());
        Console.ResetColor();
        Console.Write("\n  Оберіть пункт: ");
    }

    private void AddRegularStudent()
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("  ─── ДОДАТИ ЗВИЧАЙНОГО СТУДЕНТА ───");
        Console.ResetColor();
        Console.WriteLine("  (ПІБ має містити 3 слова: Прізвище Ім'я ПоБатькові)");

        string fullName = ReadRequired("  ПІБ               : ");
        string recordBook = ReadRequired("  Залікова (8 цифр) : ");
        DateTime dob = ReadDate("  Дата нар. (ДД.ММ.РРРР): ");
        string email = ReadLine("  Email              : ");
        DateTime enroll = ReadDate("  Дата зарах. (ДД.ММ.РРРР): ", DateTime.Today);
        double grade = ReadDouble("  Початковий бал     : ", 0, 100);
        string notes = ReadLine("  Нотатки            : ");

        var s = new Student(fullName, recordBook, dob, email, enroll) { Notes = notes };
        s.SetAverageGradeDirectly(grade);
        _group.AddMember(s);
        _logger.Info($"Додано звичайного студента: {fullName} ({recordBook})");
        Success($"  Студента '{fullName}' додано!");
        Pause();
    }

    private void AddSpecializedStudent()
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("  ─── ДОДАТИ СПЕЦІАЛІЗОВАНОГО СТУДЕНТА ───");
        Console.ResetColor();
        Console.WriteLine("  Оберіть тип студента:");
        Console.WriteLine("  1 — Відмінник (ExcellentStudent)");
        Console.WriteLine("  2 — Іноземний студент (ForeignStudent)");
        Console.WriteLine("  3 — Працюючий студент (WorkingStudent)");
        Console.WriteLine("  4 — Аспірант (GraduateStudent)");
        Console.WriteLine("  5 — Студент з відстеженням часу навчання [Варіант 10] (StudyTimeTrackedStudent)");
        Console.Write("  Ваш вибір: ");
        string typeOpt = Console.ReadLine()?.Trim() ?? "";

        if (typeOpt is not ("1" or "2" or "3" or "4" or "5"))
        {
            Warn("  Невірний вибір типу.");
            Pause();
            return;
        }

        Console.WriteLine("\n  Введіть загальні дані студента:");
        string fullName = ReadRequired("  ПІБ               : ");
        string recordBook = ReadRequired("  Залікова (8 цифр) : ");
        DateTime dob = ReadDate("  Дата нар. (ДД.ММ.РРРР): ");
        string email = ReadLine("  Email              : ");
        DateTime enroll = ReadDate("  Дата зарах. (ДД.ММ.РРРР): ", DateTime.Today);
        double grade = ReadDouble("  Початковий бал     : ", 0, 100);
        string notes = ReadLine("  Нотатки            : ");

        Student s;
        switch (typeOpt)
        {
            case "1":
                decimal bonus = (decimal)ReadDouble("  Президентська надбавка (грн) [1500]: ", 0, 10000);
                s = new ExcellentStudent(fullName, recordBook, dob, email, enroll, bonus);
                break;
            case "2":
                string country = ReadRequired("  Країна походження : ");
                DateTime visa = ReadDate("  Дія візи до (ДД.ММ.РРРР): ");
                s = new ForeignStudent(fullName, recordBook, dob, email, enroll, country, visa);
                break;
            case "3":
                string company = ReadRequired("  Компанія          : ");
                int hours = (int)ReadDouble("  Годин роботи/тиж.  : ", 0, 80);
                s = new WorkingStudent(fullName, recordBook, dob, email, enroll, company, hours);
                break;
            case "4":
                string supervisor = ReadRequired("  Наук. керівник    : ");
                string thesis = ReadRequired("  Тема дисертації   : ");
                s = new GraduateStudent(fullName, recordBook, dob, email, enroll, supervisor, thesis);
                break;
            case "5":
                int target = (int)ReadDouble("  План годин навчання [30]: ", 1, 500);
                string mentor = ReadRequired("  Ім'я ментора      : ");
                s = new StudyTimeTrackedStudent(fullName, recordBook, dob, email, enroll, target, mentor);
                s.StudyDuration = new StudyTime(25, 0);
                break;
            default:
                return;
        }

        s.SetAverageGradeDirectly(grade);
        s.Notes = notes;
        _group.AddMember(s);

        _logger.Info($"Додано спеціалізованого студента ({s.GetType().Name}): {fullName} ({recordBook})");
        Success($"  Студента '{fullName}' типу {s.GetType().Name} додано!");
        Pause();
    }

    private void ListAllMembers()
    {
        var list = _group.GetAllMembers();
        if (list.Count == 0) { Warn("  Група порожня."); Pause(); return; }

        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("\n  ─── СПИСОК ЧЛЕНІВ УНІВЕРСИТЕТУ (ПОЛІМОРФІЗМ) ───");
        Console.WriteLine(new string('─', 80));
        for (int i = 0; i < list.Count; i++)
        {
            Console.WriteLine($"  {i + 1,-3} [{list[i].GetType().Name}] {list[i].GetInfo()}");
        }
        Console.WriteLine(new string('─', 80));
        Console.ResetColor();
        Pause();
    }

    private void CalculateAllScholarships()
    {
        var list = _group.GetAllMembers();
        if (list.Count == 0) { Warn("  Група порожня."); Pause(); return; }

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("\n  ─── ВІДОМІСТЬ НАРАХУВАННЯ СТИПЕНДІЙ ───");
        Console.WriteLine($"  {"Тип",-25} {"ПІБ",-30} {"Стипендія"}");
        Console.WriteLine(new string('─', 70));
        foreach (var m in list)
        {
            Console.WriteLine($"  {m.GetType().Name,-25} {m.FullName,-30} {m.CalculateScholarship(),12:C}");
        }
        Console.WriteLine(new string('─', 70));
        Console.WriteLine($"  Загальна сума виплат: {_group.GetTotalScholarship():C}");
        Console.ResetColor();
        Pause();
    }

    private void ShowSpecificTypeMembers()
    {
        Console.WriteLine("  Оберіть тип для фільтрації:");
        Console.WriteLine("  1 — Звичайні студенти (Student)");
        Console.WriteLine("  2 — Відмінники (ExcellentStudent)");
        Console.WriteLine("  3 — Іноземні студенти (ForeignStudent)");
        Console.WriteLine("  4 — Працюючі студенти (WorkingStudent)");
        Console.WriteLine("  5 — Аспіранти (GraduateStudent)");
        Console.WriteLine("  6 — З відстеженням часу (StudyTimeTrackedStudent)");
        Console.Write("  Ваш вибір: ");
        string opt = Console.ReadLine()?.Trim() ?? "";

        Console.ForegroundColor = ConsoleColor.Cyan;
        switch (opt)
        {
            case "1":
                var students = _group.GetMembersByType<Student>().Where(x => x.GetType() == typeof(Student)).ToList();
                PrintFiltered(students);
                break;
            case "2":
                PrintFiltered(_group.GetMembersByType<ExcellentStudent>());
                break;
            case "3":
                PrintFiltered(_group.GetMembersByType<ForeignStudent>());
                break;
            case "4":
                PrintFiltered(_group.GetMembersByType<WorkingStudent>());
                break;
            case "5":
                PrintFiltered(_group.GetMembersByType<GraduateStudent>());
                break;
            case "6":
                PrintFiltered(_group.GetMembersByType<StudyTimeTrackedStudent>());
                break;
            default:
                Warn("  Невірний вибір.");
                break;
        }
        Console.ResetColor();
        Pause();
    }

    private void PrintFiltered<T>(List<T> list) where T : UniversityMember
    {
        Console.WriteLine($"\n  Знайдено членів типу {typeof(T).Name}: {list.Count}");
        Console.WriteLine(new string('─', 70));
        foreach (var m in list)
        {
            Console.WriteLine($"  • {m.FullName} | {m.GetInfo()}");
        }
        Console.WriteLine(new string('─', 70));
    }

    private void TestHierarchyAndBaseOverride()
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("  ─── ТЕСТУВАННЯ ІЄРАРХІЇ ТА РОБОТИ BASE / OVERRIDE ───");
        Console.ResetColor();

        Console.WriteLine("  1. Створення об'єкта Person неможливе, оскільки він абстрактний (public abstract class Person).");
        Console.WriteLine("  2. Створення об'єкта UniversityMember неможливе (public abstract class UniversityMember).");
        Console.WriteLine("  3. Створюємо аспіранта (GraduateStudent) через конструктор з base():");

        var gs = new GraduateStudent("Коваленко Сергій Петрович", "88888888", new DateTime(2000, 5, 15), "kovalenko@uni.edu.ua", DateTime.Today.AddYears(-1), "д.т.н. Сидоров І.І.", "Розробка систем штучного інтелекту");
        gs.SetAverageGradeDirectly(95);

        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine($"     Тип об'єкта: {gs.GetType().FullName}");
        Console.WriteLine($"     Виклик gs.GetInfo() [override, використовує base.GetInfo()]:");
        Console.WriteLine($"     -> {gs.GetInfo()}");
        Console.WriteLine($"     Розрахунок стипендії gs.CalculateScholarship(): {gs.CalculateScholarship():C}");
        Console.ResetColor();

        Console.WriteLine("\n  4. Створюємо студента з відстеженням часу (StudyTimeTrackedStudent, Варіант 10) і перевіряємо бонус:");
        var st = new StudyTimeTrackedStudent("Петренко Іван Васильович", "77777777", new DateTime(2004, 3, 20), "petrenko@uni.edu.ua", DateTime.Today, 40, "проф. Шевченко Т.Г.");
        st.SetAverageGradeDirectly(85);
        st.StudyDuration = new StudyTime(45, 30);

        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine($"     План годин: {st.TargetStudyHours} год. Фактично навчався: {st.StudyDuration}");
        Console.WriteLine($"     Стипендія з бонусом за години: {st.CalculateScholarship():C}");
        Console.ResetColor();

        Pause();
    }

    private void RemoveStudent()
    {
        string rb = ReadRequired("  Номер залікової: ");
        var s = _group.FindStudent(rb);
        if (s == null) { Warn("  Не знайдено."); Pause(); return; }
        Console.WriteLine($"  Знайдено: {s.FullName}");
        Console.Write("  Підтвердити видалення (т/н)? ");
        if (Console.ReadLine()?.Trim().ToLower() == "т")
        {
            _group.RemoveStudent(rb);
            _logger.Warning($"Видалено студента: {s.FullName} ({rb})");
            Success("  Видалено.");
        }
        else Console.WriteLine("  Скасовано.");
        Pause();
    }

    private void ListAllStudents()
    {
        var list = _group.GetAllStudents();
        if (list.Count == 0) { Warn("  Група порожня."); Pause(); return; }

        var sb = new StringBuilder();
        sb.AppendLine($"\n  {"№",-4} {"Залікова",-10} {"ПІБ",-32} {"Бал",6}  {"Статус"}");
        sb.AppendLine($"  {new string('─', 70)}");
        for (int i = 0; i < list.Count; i++)
            sb.AppendLine($"  {i + 1,-4} {list[i].RecordBookNumber,-10} {list[i].FullName,-32} {list[i].AverageGrade,6:F2}  {list[i].GetStatusDisplay()}");

        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.Write(sb.ToString());
        Console.ResetColor();
        Pause();
    }

    private void SearchStudent()
    {
        Console.WriteLine("  1 — За заліковою  2 — За ПІБ  3 — За ключовим словом");
        Console.Write("  Оберіть: ");
        string opt = Console.ReadLine()?.Trim() ?? "";

        if (opt == "1")
        {
            string rb = ReadRequired("  Залікова: ");
            var s = _group.FindStudent(rb);
            if (s != null) s.ShowDetailedInfo(); else Warn("  Не знайдено.");
        }
        else if (opt == "2")
        {
            string q = ReadRequired("  Частина ПІБ: ");
            var res = _group.FindStudentByName(q);
            foreach (var s in res) Console.WriteLine($"  {s}");
            if (res.Count == 0) Warn("  Нічого не знайдено.");
        }
        else if (opt == "3")
        {
            string kw = ReadRequired("  Ключове слово: ");
            var res = _group.GetAllStudents().Where(s => s.ContainsKeyword(kw)).ToList();
            Console.WriteLine($"  Знайдено {res.Count} студентів з ключовим словом «{kw}»:");
            foreach (var s in res) Console.WriteLine($"  {s}");
            if (res.Count == 0) Warn("  Нічого не знайдено.");
        }
        else Warn("  Невірний вибір.");
        Pause();
    }

    private void EditStudent()
    {
        string rb = ReadRequired("  Залікова студента: ");
        var s = _group.FindStudent(rb);
        if (s == null) { Warn("  Не знайдено."); Pause(); return; }

        Console.WriteLine($"  Редагуємо: {s.FullName}");
        Console.WriteLine("  1 — Статус  2 — Нотатки  3 — Середній бал  4 — Email");
        Console.Write("  Оберіть поле: ");
        string opt = Console.ReadLine()?.Trim() ?? "";

        switch (opt)
        {
            case "1":
                Console.WriteLine("  0=Активний 1=Академвідпустка 2=Відрахований 3=Випускник");
                if (int.TryParse(Console.ReadLine()?.Trim(), out int st) && st >= 0 && st <= 3)
                    s.Status = (StudentStatus)st;
                break;
            case "2":
                Console.Write("  Нові нотатки: ");
                s.Notes = Console.ReadLine()?.Trim() ?? s.Notes;
                break;
            case "3":
                double g = ReadDouble("  Новий бал: ", 0, 100);
                s.SetAverageGradeDirectly(g);
                break;
            case "4":
                Console.Write("  Новий email: ");
                s.PersonalEmail = Console.ReadLine()?.Trim() ?? s.PersonalEmail;
                break;
            default:
                Warn("  Невірний вибір."); Pause(); return;
        }
        _logger.Info($"Редаговано студента: {s.FullName} ({rb}), поле #{opt}");
        Success("  Збережено.");
        Pause();
    }

    private void ShowExcellentAndFailing()
    {
        var excellent = _group.GetExcellentStudents();
        var failing = _group.GetFailingStudents();

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"  ─── ВІДМІННИКИ (≥90 балів) — {excellent.Count} ───");
        Console.ResetColor();
        foreach (var s in excellent)
            Console.WriteLine($"    {s.RecordBookNumber,-10} {s.FullName,-32} {s.AverageGrade:F2}");

        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"\n  ─── НЕВСТИГАЮЧІ (<60 балів) — {failing.Count} ───");
        Console.ResetColor();
        foreach (var s in failing)
            Console.WriteLine($"    {s.RecordBookNumber,-10} {s.FullName,-32} {s.AverageGrade:F2}");

        Pause();
    }

    private void SaveData()
    {
        Console.Write($"  Шлях [{SaveFile}]: ");
        string path = Console.ReadLine()?.Trim() ?? string.Empty;
        if (string.IsNullOrEmpty(path)) path = SaveFile;
        _group.SaveToFile(path);
        _logger.Info($"Дані збережено у '{path}'.");
        Success($"  Збережено у '{path}'.");
        Pause();
    }

    private void LoadData()
    {
        Console.Write($"  Шлях [{SaveFile}]: ");
        string path = Console.ReadLine()?.Trim() ?? string.Empty;
        if (string.IsNullOrEmpty(path)) path = SaveFile;
        _group.LoadFromFile(path);
        _logger.Info($"Дані завантажено з '{path}'.");
        Success($"  Завантажено з '{path}'.");
        Pause();
    }

    private void SearchByFragment()
    {
        string fragment = ReadRequired("  Фрагмент ПІБ: ");
        string result = _group.SearchByNameFragment(fragment);
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine(result);
        Console.ResetColor();
        _logger.Debug($"Пошук за фрагментом '{fragment}'.");
        Pause();
    }

    private void GenerateGroupReport()
    {
        string report = _processor.BuildGroupReport(_group);
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine(report);
        Console.ResetColor();

        Console.Write("  Зберегти у файл? (т/н): ");
        if (Console.ReadLine()?.Trim().ToLower() == "т")
        {
            string path = $"group_report_{DateTime.Now:yyyyMMdd_HHmm}.txt";
            File.WriteAllText(path, report, Encoding.UTF8);
            _logger.Info($"Звіт збережено у '{path}'.");
            Success($"  Збережено: {path}");
        }
        Pause();
    }

    private void NormalizeNotes()
    {
        var students = _group.GetAllStudents();
        int count = 0;
        foreach (var s in students)
        {
            if (!string.IsNullOrWhiteSpace(s.Notes))
            {
                string normalized = _processor.Normalize(s.Notes);
                if (normalized != s.Notes)
                {
                    s.Notes = normalized;
                    count++;
                }
            }
        }
        _logger.Info($"Нормалізовано нотатки {count} студентів.");
        Success($"  Нормалізовано нотатки у {count} студентів.");
        Pause();
    }

    private void CheckPalindromes()
    {
        var students = _group.GetAllStudents();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("  ─── Перевірка паліндромів у нотатках ───");
        Console.ResetColor();
        bool found = false;
        foreach (var s in students)
        {
            if (string.IsNullOrWhiteSpace(s.Notes)) continue;
            var words = s.Notes.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var palindromes = words.Where(w => w.Length > 2 && _processor.IsPalindrome(w)).ToList();
            if (palindromes.Count > 0)
            {
                Console.WriteLine($"  {s.FullName}: паліндроми → {string.Join(", ", palindromes)}");
                found = true;
            }
            if (_processor.IsPalindrome(s.Notes))
                Console.WriteLine($"  {s.FullName}: ВСЯ НОТАТКА є паліндромом!");
        }
        if (!found) Console.WriteLine("  Паліндромів у нотатках не знайдено.");
        Pause();
    }

    private void ExportToCsv()
    {
        string csv = _group.ExportToCsv();
        string path = $"group_export_{DateTime.Now:yyyyMMdd_HHmm}.csv";
        File.WriteAllText(path, csv, Encoding.UTF8);
        _logger.Info($"Експортовано CSV: '{path}' ({_group.GroupSize} членів).");
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine(csv.Split('\n').First());
        Console.ResetColor();
        Success($"  Збережено: {path}  ({_group.GroupSize} рядків)");
        Pause();
    }

    private void ImportFromText()
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("  Формат: ПІБ;Залікова;ДД.ММ.РРРР;email;дата_зарах;бал[;нотатки]");
        Console.WriteLine("  Введіть рядки (порожній рядок = кінець):");
        Console.ResetColor();

        var lines = new StringBuilder();
        string? line;
        while (!string.IsNullOrEmpty(line = Console.ReadLine()))
            lines.AppendLine(line);

        var (added, skipped, errors) = _group.ImportStudentsFromText(lines.ToString());
        _logger.Info($"Імпорт: додано {added}, пропущено {skipped}.");
        Success($"  Додано: {added}, пропущено: {skipped}.");
        if (errors.Count > 0)
        {
            Warn("  Помилки:");
            foreach (var err in errors) Console.WriteLine($"    • {err}");
        }
        Pause();
    }

    private void ShowLogs()
    {
        Console.WriteLine("  1 — Всі  2 — INFO  3 — WARN  4 — ERROR  5 — Останні 10");
        Console.Write("  Оберіть: ");
        string opt = Console.ReadLine()?.Trim() ?? "1";

        string logText = opt switch
        {
            "2" => _logger.GetLogsByLevel("INFO"),
            "3" => _logger.GetLogsByLevel("WARN"),
            "4" => _logger.GetLogsByLevel("ERROR"),
            "5" => _logger.GetLast(10),
            _ => _logger.GetFullLog()
        };

        Console.ForegroundColor = ConsoleColor.Gray;
        Console.WriteLine(logText);
        Console.ResetColor();

        Console.Write("  Зберегти у файл? (т/н): ");
        if (Console.ReadLine()?.Trim().ToLower() == "т")
            _logger.SaveToFile("system_log.txt");
        Pause();
    }

    private void PerformanceTest()
    {
        Console.Write("  Кількість ітерацій [1000]: ");
        string? inp = Console.ReadLine()?.Trim();
        int iter = int.TryParse(inp, out int v) ? v : 1000;

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"\n  Тестуємо {iter} ітерацій...");
        Console.ResetColor();

        string result = _processor.ComparePerformance(iter);
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine(result);
        Console.ResetColor();
        _logger.Info($"Тест продуктивності ({iter} ітерацій) виконано.");
        Pause();
    }

    private void TextTools()
    {
        Console.WriteLine("  1 — Реверс рядка");
        Console.WriteLine("  2 — -Підрахунок слів");
        Console.WriteLine("  3 — Підрахунок символів");
        Console.WriteLine("  4 — Нормалізація тексту");
        Console.WriteLine("  5 — Перевірка паліндрому");
        Console.WriteLine("  6 — Масова заміна");
        Console.WriteLine("  7 — Розбиття на речення");
        Console.Write("  Оберіть: ");
        string opt = Console.ReadLine()?.Trim() ?? "";
        string text = ReadRequired("  Введіть текст: ");

        switch (opt)
        {
            case "1":
                Console.WriteLine($"  Реверс: {_processor.Reverse(text)}");
                break;
            case "2":
                Console.WriteLine($"  Кількість слів: {_processor.CountWords(text)}");
                break;
            case "3":
                Console.WriteLine($"  Символів (без пробілів): {_processor.CountCharacters(text)}");
                Console.WriteLine($"  Символів (з пробілами)  : {_processor.CountCharacters(text, false)}");
                break;
            case "4":
                Console.WriteLine($"  Нормалізовано: «{_processor.Normalize(text)}»");
                break;
            case "5":
                bool isPalin = _processor.IsPalindrome(text);
                Console.WriteLine($"  «{text}» — {(isPalin ? "✓ паліндром" : "✗ не паліндром")}");
                break;
            case "6":
                Console.WriteLine("  Введіть заміни у форматі «старе=нове» (порожній рядок = кінець):");
                var repl = new Dictionary<string, string>();
                string? r;
                while (!string.IsNullOrEmpty(r = Console.ReadLine()))
                {
                    var parts = r.Split('=', 2);
                    if (parts.Length == 2) repl[parts[0]] = parts[1];
                }
                Console.WriteLine($"  Результат: {_processor.ReplaceMultiple(text, repl)}");
                break;
            case "7":
                var sentences = _processor.SplitIntoSentences(text);
                Console.WriteLine($"  Речень: {sentences.Length}");
                for (int i = 0; i < sentences.Length; i++)
                    Console.WriteLine($"  {i + 1}. {sentences[i]}");
                break;
            default:
                Warn("  Невірний вибір.");
                break;
        }
        Pause();
    }

    private void WordFrequencyMenu()
    {
        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.WriteLine("  ═══ АНАЛІЗ ЧАСТОТИ СЛІВ [ВАРІАНТ 10] ═══");
        Console.ResetColor();
        Console.WriteLine("  1 — Аналіз введеного тексту (топ-10)");
        Console.WriteLine("  2 — Аналіз всієї групи");
        Console.WriteLine("  3 — Хмара слів (введений текст)");
        Console.WriteLine("  4 — Порівняти двох студентів");
        Console.WriteLine("  5 — Аналіз нотаток конкретного студента");
        Console.Write("  Оберіть: ");
        string opt = Console.ReadLine()?.Trim() ?? "";

        switch (opt)
        {
            case "1":
                string text = ReadRequired("  Введіть текст: ");
                Console.Write("  Кількість топ-слів [10]: ");
                int n = int.TryParse(Console.ReadLine()?.Trim(), out int v) ? v : 10;
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine(_wfa.TopWords(text, n));
                Console.ResetColor();
                break;

            case "2":
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine(_wfa.AnalyzeGroup(_group));
                Console.ResetColor();
                break;

            case "3":
                string t2 = ReadRequired("  Введіть текст: ");
                Console.ForegroundColor = ConsoleColor.Magenta;
                Console.WriteLine(_wfa.BuildWordCloud(t2));
                Console.ResetColor();
                break;

            case "4":
                string rbA = ReadRequired("  Залікова студента A: ");
                string rbB = ReadRequired("  Залікова студента B: ");
                var sA = _group.FindStudent(rbA);
                var sB = _group.FindStudent(rbB);
                if (sA == null || sB == null) { Warn("  Студента не знайдено."); }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine(_wfa.CompareStudents(sA, sB));
                    Console.ResetColor();
                }
                break;

            case "5":
                string rb = ReadRequired("  Залікова студента: ");
                var s = _group.FindStudent(rb);
                if (s == null) { Warn("  Не знайдено."); }
                else
                {
                    string studentText = $"{s.FullName} {s.Notes}";
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine($"  Текст аналізу: «{studentText}»");
                    Console.WriteLine(_wfa.TopWords(studentText, 10));
                    Console.WriteLine(_wfa.BuildWordCloud(studentText));
                    Console.ResetColor();
                }
                break;

            default:
                Warn("  Невірний вибір.");
                break;
        }
        _logger.Debug($"Частотний аналіз, опція #{opt}.");
        Pause();
    }

    private static string ReadRequired(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? val = Console.ReadLine()?.Trim();
            if (!string.IsNullOrEmpty(val)) return val;
            Warn("  Обов'язкове поле.");
        }
    }

    private static string ReadLine(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine()?.Trim() ?? string.Empty;
    }

    private static DateTime ReadDate(string prompt, DateTime? def = null)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(input) && def.HasValue) return def.Value;
            if (DateTime.TryParseExact(input, "dd.MM.yyyy",
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None, out DateTime dt))
                return dt;
            Warn("  Невірний формат. Введіть ДД.ММ.РРРР.");
        }
    }

    private static double ReadDouble(string prompt, double min, double max)
    {
        while (true)
        {
            Console.Write(prompt);
            if (double.TryParse(Console.ReadLine()?.Trim(),
                System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out double v)
                && v >= min && v <= max)
                return v;
            Warn($"  Введіть число від {min} до {max}.");
        }
    }

    private static void Success(string msg)
    { Console.ForegroundColor = ConsoleColor.Green; Console.WriteLine(msg); Console.ResetColor(); }

    private static void Warn(string msg)
    { Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine(msg); Console.ResetColor(); }

    private static void Pause()
    {
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.Write("\n  Натисніть Enter для продовження...");
        Console.ResetColor();
        Console.ReadLine();
    }

    private void CompareStudents()
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("  ─── ПОРІВНЯННЯ ДВОХ СТУДЕНТІВ (ОПЕРАТОРИ >, <, ==) ───");
        Console.ResetColor();
        string rbA = ReadRequired("  Залікова студента A: ");
        string rbB = ReadRequired("  Залікова студента B: ");
        var sA = _group.FindStudent(rbA);
        var sB = _group.FindStudent(rbB);
        if (sA == null || sB == null) { Warn("  Студента(ів) не знайдено."); Pause(); return; }

        Console.WriteLine($"\n  Студент A: {sA.FullName} (Бал: {sA.AverageGrade}, Прогрес: {sA.CourseProgress}%)");
        Console.WriteLine($"  Студент B: {sB.FullName} (Бал: {sB.AverageGrade}, Прогрес: {sB.CourseProgress}%)");
        Console.WriteLine("  Результати порівняння:");

        if (sA > sB) Console.WriteLine("  [>]  Студент A кращий за Студента B (sA > sB == true)");
        else if (sA < sB) Console.WriteLine("  [<]  Студент A гірший за Студента B (sA < sB == true)");
        else Console.WriteLine("  [==] Студенти рівні за балом та прогресом (sA == sB == true)");

        Console.WriteLine($"  sA >= sB: {sA >= sB}");
        Console.WriteLine($"  sA <= sB: {sA <= sB}");
        Console.WriteLine($"  sA == sB: {sA == sB}");
        Console.WriteLine($"  sA != sB: {sA != sB}");
        Pause();
    }

    private void MergeGroups()
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("  ─── ОБ'ЄДНАННЯ ДВОХ ГРУП (ОПЕРАТОР +) ───");
        Console.ResetColor();

        var group2 = new StudentGroup("КН-22", "Комп'ютерні науки", course: 2);
        var s1 = new Student("Дмитренко Олег Юрійович", "99999999", new DateTime(2003, 1, 1), "oleg@example.com", DateTime.Today)
        {
            CourseProgress = 80
        };
        s1.Grades.AddRange(new GradePoint[] { 8.5, 9.0 });
        group2.AddMember(s1);

        Console.WriteLine($"  Група 1: {_group.GroupName} ({_group.GroupSize} членів)");
        Console.WriteLine($"  Група 2: {group2.GroupName} ({group2.GroupSize} членів, перший: {s1.FullName})");

        var merged = _group + group2;
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"  Успішно об'єднано! Нова група: {merged.GroupName} ({merged.GroupSize} членів)");
        Console.ResetColor();

        foreach (var s in merged.GetAllStudents())
            Console.WriteLine($"    • {s.FullName} (Бал: {s.AverageGrade})");

        Pause();
    }

    private void DemoVector()
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("  ─── ДЕМОНСТРАЦІЯ КЛАСУ Vector ───");
        Console.ResetColor();

        var v1 = new Vector(3, 4, 0);
        var v2 = new Vector(1, 2, 3);

        Console.WriteLine($"  v1 = {v1}");
        Console.WriteLine($"  v2 = {v2}");
        Console.WriteLine($"  v1 + v2 = {v1 + v2}");
        Console.WriteLine($"  v1 - v2 = {v1 - v2}");
        Console.WriteLine($"  v1 * 2.5 = {v1 * 2.5}");
        Console.WriteLine($"  v1 == v2: {v1 == v2}");
        Console.WriteLine($"  v1 > v2: {v1 > v2} (порівняння за довжиною: {(double)v1:F2} vs {(double)v2:F2})");

        Console.WriteLine($"  Унарний ++ для v1: {++v1}");
        Console.WriteLine($"  Унарний -- для v2: {--v2}");

        double len = v1;
        Console.WriteLine($"  Довжина v1 (double): {len:F4}");
        Pause();
    }

    private void DemoGradePoint()
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("  ─── ДЕМОНСТРАЦІЯ КЛАСУ GradePoint ───");
        Console.ResetColor();

        GradePoint g1 = 7.5;
        GradePoint g2 = 8.5;

        Console.WriteLine($"  g1 = {g1} ( Value: {g1.Value} )");
        Console.WriteLine($"  g2 = {g2} ( Value: {g2.Value} )");
        Console.WriteLine($"  g1 + g2 = {g1 + g2} (ліміт 10.0)");

        Console.WriteLine($"  g1 > g2: {g1 > g2}");
        Console.WriteLine($"  g1 < g2: {g1 < g2}");
        Console.WriteLine($"  g1 == g2: {g1 == g2}");

        Console.WriteLine($"  ++g1 = {++g1}");
        Console.WriteLine($"  --g2 = {--g2}");

        if (g2) Console.WriteLine($"  Оцінка {g2} є відмінною (true == >= 8.0)");
        else Console.WriteLine($"  Оцінка {g2} не є відмінною (false == < 8.0)");

        double d = g1;
        Console.WriteLine($"  GradePoint в double: {d:F2}");
        Pause();
    }

    private void FindBestStudent()
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("  ─── ПОШУК НАЙКРАЩОГО СТУДЕНТА (ОПЕРАТОРИ ПОРІВНЯННЯ) ───");
        Console.ResetColor();

        var best = _group.BestStudent();
        if (best == null) Warn("  Група порожня.");
        else
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"  Найкращий студент групи за середнім балом та прогресом:");
            Console.ResetColor();
            best.ShowDetailedInfo();
        }
        Pause();
    }

    private void TestAllOperators()
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("  ─── ТЕСТУВАННЯ ПЕРЕВАНТАЖЕНИХ ОПЕРАТОРІВ (ЗВ'ЯЗКА СТУДЕНТІВ) ───");
        Console.ResetColor();

        var list = _group.GetAllStudents();
        if (list.Count < 2) { Warn("  Потрібно щонайменше 2 студенти в групі."); Pause(); return; }

        var s1 = list[0];
        var s2 = list[1];

        Console.WriteLine($"  Студент 1: {s1.FullName} (Бал: {s1.AverageGrade}, Прогрес: {s1.CourseProgress}%)");
        Console.WriteLine($"  Студент 2: {s2.FullName} (Бал: {s2.AverageGrade}, Прогрес: {s2.CourseProgress}%)");

        Console.WriteLine("\n  [+] Об'єднання двох студентів в командний профіль (s1 + s2):");
        var team = s1 + s2;
        team.ShowDetailedInfo();

        Pause();
    }

    private void DemoStudyTime()
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("  ─── ДЕМОНСТРАЦІЯ ВАРІАНТА 10 (КЛАС StudyTime) ───");
        Console.ResetColor();

        var t1 = new StudyTime(1, 45);
        var t2 = new StudyTime(2, 30);

        Console.WriteLine($"  Час 1 (t1) = {t1}");
        Console.WriteLine($"  Час 2 (t2) = {t2}");
        Console.WriteLine($"  t1 + t2 = {t1 + t2}");
        Console.WriteLine($"  t2 - t1 = {t2 - t1}");
        Console.WriteLine($"  t1 * 3 = {t1 * 3}");
        Console.WriteLine($"  t1 > t2: {t1 > t2}");
        Console.WriteLine($"  t1 < t2: {t1 < t2}");
        Console.WriteLine($"  t1 == t2: {t1 == t2}");

        Console.WriteLine($"  ++t1 = {++t1}");
        Console.WriteLine($"  --t2 = {--t2}");

        double hours = t1;
        Console.WriteLine($"  t1 у годинах (double): {hours:F2}");

        StudyTime t3 = (StudyTime)150;
        Console.WriteLine($"  150 хвилин у StudyTime (явне приведення): {t3}");
        Pause();
    }

    private void AddShapeToStudent()
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("  ─── ДОДАТИ ФІГУРУ ДО СТУДЕНТА ───");
        Console.ResetColor();
        string rb = ReadRequired("  Залікова студента: ");
        var s = _group.FindStudent(rb);
        if (s == null) { Warn("  Студента не знайдено."); Pause(); return; }

        Console.WriteLine($"  Студент: {s.FullName}");
        Console.WriteLine("  Оберіть тип фігури:");
        Console.WriteLine("  1 — Коло (Circle)");
        Console.WriteLine("  2 — Прямокутник (Rectangle)");
        Console.WriteLine("  3 — Трикутник (Triangle)");
        Console.WriteLine("  4 — Квадрат (Square)");
        Console.Write("  Ваш вибір: ");
        string typeOpt = Console.ReadLine()?.Trim() ?? "";

        string color = ReadRequired("  Колір фігури: ");
        Shape shape;

        try
        {
            switch (typeOpt)
            {
                case "1":
                    double r = ReadDouble("  Радіус: ", 0.1, 1000);
                    shape = new Circle(r, color);
                    break;
                case "2":
                    double w = ReadDouble("  Ширина: ", 0.1, 1000);
                    double h = ReadDouble("  Висота: ", 0.1, 1000);
                    shape = new Rectangle(w, h, color);
                    break;
                case "3":
                    double a = ReadDouble("  Сторона A: ", 0.1, 1000);
                    double b = ReadDouble("  Сторона B: ", 0.1, 1000);
                    double c = ReadDouble("  Сторона C: ", 0.1, 1000);
                    shape = new Triangle(a, b, c, color);
                    break;
                case "4":
                    double side = ReadDouble("  Сторона: ", 0.1, 1000);
                    shape = new Square(side, color);
                    break;
                default:
                    Warn("  Невірний вибір фігури.");
                    Pause();
                    return;
            }

            s.Shapes.Add(shape);
            _logger.Info($"Додано фігуру {shape.GetType().Name} до студента {s.FullName}.");
            Success($"  Фігуру '{shape.Name}' додано успішно!");
        }
        catch (Exception ex)
        {
            Warn($"  Помилка створення фігури: {ex.Message}");
        }
        Pause();
    }

    private void ListStudentShapes()
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("  ─── ФІГУРИ СТУДЕНТА ───");
        Console.ResetColor();
        string rb = ReadRequired("  Залікова студента: ");
        var s = _group.FindStudent(rb);
        if (s == null) { Warn("  Студента не знайдено."); Pause(); return; }

        Console.WriteLine($"\n  Студент: {s.FullName}");
        Console.WriteLine($"  Кількість фігур: {s.Shapes.Count}");
        Console.WriteLine(new string('─', 70));
        for (int i = 0; i < s.Shapes.Count; i++)
        {
            var sh = s.Shapes[i];
            Console.WriteLine($"  {i + 1}. {sh.GetPrintInfo()}");
        }
        Console.WriteLine(new string('─', 70));
        Pause();
    }

    private void DrawGroupShapes()
    {
        _group.DrawAllShapes();
        Pause();
    }

    private void ResizeGroupShapes()
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("  ─── ЗМІНА РОЗМІРУ ФІГУР ГРУПИ ───");
        Console.ResetColor();
        double factor = ReadDouble("  Коефіцієнт масштабування (наприклад, 1.5 або 0.5): ", 0.01, 100);
        _group.ResizeAllShapes(factor);
        _logger.Info($"Масштабовано всі фігури групи на коефіцієнт {factor}.");
        Success($"  Усі фігури масштабовано на {factor}!");
        Pause();
    }

    private void ShowTotalAreaOfGroupShapes()
    {
        double area = _group.GetTotalAreaOfAllShapes();
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"\n  Загальна площа всіх фігур студентів групи: {area:F4}");
        Console.ResetColor();
        Pause();
    }

    private void TestShapeInterfaces()
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("  ─── ТЕСТУВАННЯ ІНТЕРФЕЙСІВ ФІГУР ───");
        Console.ResetColor();

        Shape circle = new Circle(5, "Червоний");
        Shape rect = new Rectangle(4, 6, "Синій");

        Console.WriteLine("  1. Тестуємо IPrintable (GetPrintInfo):");
        Console.WriteLine($"     Коло: {circle.GetPrintInfo()}");
        Console.WriteLine($"     Прямокутник: {rect.GetPrintInfo()}");

        Console.WriteLine("\n  2. Тестуємо IResizable (Resize * 2):");
        if (circle is IResizable rc) { rc.Resize(2); Console.WriteLine($"     Нове коло: {circle.GetPrintInfo()}"); }
        if (rect is IResizable rr) { rr.Resize(2); Console.WriteLine($"     Новий прямокутник: {rect.GetPrintInfo()}"); }

        Console.WriteLine("\n  3. Тестуємо IDrawable (Draw):");
        if (circle is IDrawable dc) dc.Draw();
        if (rect is IDrawable dr) dr.Draw();

        Pause();
    }

    private void DemoDynamicBinding()
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("  ─── ДЕМОНСТРАЦІЯ ДИНАМІЧНОГО ЗВ'ЯЗУВАННЯ (POLYMORPHISM) ───");
        Console.ResetColor();

        Shape[] shapes = new Shape[]
        {
            new Circle(3, "Жовтий"),
            new Rectangle(2, 5, "Зелений"),
            new Triangle(3, 4, 5, "Білий"),
            new Square(4, "Фіолетовий")
        };

        Console.WriteLine("  Викликаємо віртуальний метод GetDescription() та CalculateArea() для кожного елемента Shape[]:");
        Console.WriteLine(new string('─', 75));
        foreach (var sh in shapes)
        {
            Console.WriteLine($"  Тип об'єкта: {sh.GetType().Name,-12} | {sh.GetDescription()} | Площа: {sh.CalculateArea(),6:F2}");
        }
        Console.WriteLine(new string('─', 75));
        Pause();
    }

    private void DemoPointStruct()
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("  ─── ДЕМОНСТРАЦІЯ СТРУКТУРИ Point ───");
        Console.ResetColor();

        Point p1 = new Point(3, 4);
        Point p2 = new Point(1.5, 2.5);

        Console.WriteLine($"  Точка 1 (p1) = {p1}");
        Console.WriteLine($"  Точка 2 (p2) = {p2}");
        Console.WriteLine($"  p1 + p2 = {p1 + p2}");
        Console.WriteLine($"  p1 - p2 = {p1 - p2}");
        Console.WriteLine($"  p1 == p2: {p1 == p2}");
        Console.WriteLine($"  p1 != p2: {p1 != p2}");

        // Призначимо точку як фізичне місце студента
        var list = _group.GetAllStudents();
        if (list.Count > 0)
        {
            list[0].PhysicalSeat = p1;
            Console.WriteLine($"\n  Студенту {list[0].FullName} призначено фізичне місце: {list[0].PhysicalSeat}");
        }
        Pause();
    }

    private void DemoComplexNumberStruct()
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("  ─── ДЕМОНСТРАЦІЯ СТРУКТУРИ ComplexNumber ───");
        Console.ResetColor();

        ComplexNumber c1 = new ComplexNumber(2, 3);
        ComplexNumber c2 = new ComplexNumber(1, -2);

        Console.WriteLine($"  c1 = {c1}");
        Console.WriteLine($"  c2 = {c2}");
        Console.WriteLine($"  c1 + c2 = {c1 + c2}");
        Console.WriteLine($"  c1 - c2 = {c1 - c2}");
        Console.WriteLine($"  c1 * c2 = {c1 * c2}");
        Console.WriteLine($"  c1 == c2: {c1 == c2}");
        Pause();
    }

    private void DemoOptimizedSearchAndMapping()
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("  ─── МАПУВАННЯ ТА ОПТИМІЗОВАНИЙ ПОШУК (StudentRecord) ───");
        Console.ResetColor();

        Console.WriteLine("  1. Мапування об'єктів Student -> StudentRecord struct:");
        var records = _group.GetStudentRecords();
        if (records.Length == 0)
        {
            Warn("  Група порожня.");
            Pause();
            return;
        }

        foreach (var rec in records)
        {
            Console.WriteLine($"     • {rec}");
        }

        Console.WriteLine("\n  2. Оптимізований пошук по масиву структур:");
        string rb = ReadRequired("  Введіть номер залікової для пошуку: ");
        var found = _group.FindRecordOptimized(rb);
        if (found.HasValue)
        {
            Success($"     Знайдено запис: {found.Value}");
        }
        else
        {
            Warn("     Запис не знайдено.");
        }
        Pause();
    }

    private void RunPerformanceComparison()
    {
        Console.Write("  Введіть кількість елементів для тесту [100000]: ");
        string? input = Console.ReadLine()?.Trim();
        int size = int.TryParse(input, out int parsedSize) ? parsedSize : 100000;

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"\n  Запуск тесту для {size} елементів...");
        Console.ResetColor();

        string results = Praktuchna_7_Stepoviy.Services.PerformanceTest.RunComparison(size);
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine(results);
        Console.ResetColor();
        Pause();
    }
}
