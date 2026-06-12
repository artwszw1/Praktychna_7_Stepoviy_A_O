using System.Diagnostics;
using System.Text;

using Praktuchna_7_Stepoviy.Models;

namespace Praktuchna_7_Stepoviy.Services;

/// <summary>
/// Клас для обробки тексту — усі обов'язкові методи ПР №3.
/// </summary>
public class TextProcessor
{
    // ── Основні методи ───────────────────────────────────────────────────

    /// <summary>Реверс рядка через StringBuilder.</summary>
    public string Reverse(string input)
    {
        if (string.IsNullOrEmpty(input)) return input ?? string.Empty;
        var sb = new StringBuilder(input.Length);
        for (int i = input.Length - 1; i >= 0; i--)
            sb.Append(input[i]);
        return sb.ToString();
    }

    /// <summary>Підрахунок кількості слів у тексті.</summary>
    public int CountWords(string text)
    {
        if (string.IsNullOrWhiteSpace(text)) return 0;
        return text.Trim()
                   .Split(new char[] { ' ', '\t', '\n', '\r' },
                          StringSplitOptions.RemoveEmptyEntries)
                   .Length;
    }

    /// <summary>Підрахунок символів (з або без пробілів).</summary>
    public int CountCharacters(string text, bool ignoreWhitespace = true)
    {
        if (string.IsNullOrEmpty(text)) return 0;
        return ignoreWhitespace
            ? text.Count(c => !char.IsWhiteSpace(c))
            : text.Length;
    }

    /// <summary>Нормалізація: видалення зайвих пробілів, Trim.</summary>
    public string Normalize(string text)
    {
        if (string.IsNullOrEmpty(text)) return string.Empty;

        // Замінюємо будь-які послідовності пробільних символів на один пробіл
        var sb = new StringBuilder();
        bool lastWasSpace = false;

        foreach (char c in text.Trim())
        {
            if (char.IsWhiteSpace(c))
            {
                if (!lastWasSpace) sb.Append(' ');
                lastWasSpace = true;
            }
            else
            {
                sb.Append(c);
                lastWasSpace = false;
            }
        }
        return sb.ToString();
    }

    /// <summary>Перевірка чи є рядок паліндромом.</summary>
    public bool IsPalindrome(string text, bool ignoreCase = true, bool ignoreSpaces = true)
    {
        if (string.IsNullOrEmpty(text)) return false;

        string processed = text;
        if (ignoreSpaces)
            processed = new string(processed.Where(c => !char.IsWhiteSpace(c)).ToArray());
        if (ignoreCase)
            processed = processed.ToLowerInvariant();

        int left = 0, right = processed.Length - 1;
        while (left < right)
        {
            if (processed[left] != processed[right]) return false;
            left++;
            right--;
        }
        return true;
    }

    /// <summary>Масова заміна підрядків у тексті (через StringBuilder).</summary>
    public string ReplaceMultiple(string text, Dictionary<string, string> replacements)
    {
        if (string.IsNullOrEmpty(text) || replacements == null || replacements.Count == 0)
            return text ?? string.Empty;

        var sb = new StringBuilder(text);
        foreach (var (oldVal, newVal) in replacements)
            sb.Replace(oldVal, newVal);
        return sb.ToString();
    }

    /// <summary>Розбиття тексту на речення.</summary>
    public string[] SplitIntoSentences(string text)
    {
        if (string.IsNullOrWhiteSpace(text)) return Array.Empty<string>();

        var sentences = new List<string>();
        var sb = new StringBuilder();

        foreach (char c in text)
        {
            sb.Append(c);
            if (c is '.' or '!' or '?')
            {
                string sentence = sb.ToString().Trim();
                if (!string.IsNullOrWhiteSpace(sentence))
                    sentences.Add(sentence);
                sb.Clear();
            }
        }

        // Залишок (без розділового знаку в кінці)
        if (sb.Length > 0 && !string.IsNullOrWhiteSpace(sb.ToString()))
            sentences.Add(sb.ToString().Trim());

        return sentences.ToArray();
    }

    /// <summary>Генерація повного звіту групи через StringBuilder.</summary>
    public string BuildGroupReport(StudentGroup group)
    {
        var sb = new StringBuilder();
        string line = new string('=', 65);

        sb.AppendLine(line);
        sb.AppendLine($"  ПОВНИЙ ЗВІТ ГРУПИ: {group.GroupName}");
        sb.AppendLine($"  Спеціальність: {group.Specialty}  |  Курс: {group.Course}");
        sb.AppendLine($"  Дата формування: {DateTime.Now:dd.MM.yyyy HH:mm}");
        sb.AppendLine(line);

        var students = group.GetAllStudents();
        sb.AppendLine($"\n  Кількість студентів: {students.Count}");
        sb.AppendLine($"  Середній бал групи: {group.AverageGroupGrade:F2}");
        sb.AppendLine($"  Відмінників (>=90): {group.GetExcellentStudents().Count}");
        sb.AppendLine($"  Невстигаючих (<60): {group.GetFailingStudents().Count}");

        sb.AppendLine($"\n  {"№",-4} {"Залікова",-10} {"ПІБ",-32} {"Бал",6}  {"Статус",-20}");
        sb.AppendLine($"  {new string('-', 78)}");

        for (int i = 0; i < students.Count; i++)
        {
            var s = students[i];
            sb.AppendLine($"  {i + 1,-4} {s.RecordBookNumber,-10} {s.FullName,-32} {s.AverageGrade,6:F2}  {s.GetStatusDisplay(),-20}");
        }

        sb.AppendLine($"\n  {line}");

        // Відмінники
        var excellent = group.GetExcellentStudents();
        if (excellent.Count > 0)
        {
            sb.AppendLine("\n  ВІДМІННИКИ:");
            foreach (var s in excellent)
                sb.AppendLine($"    • {s.FullName} — {s.AverageGrade:F2}");
        }

        // Невстигаючі
        var failing = group.GetFailingStudents();
        if (failing.Count > 0)
        {
            sb.AppendLine("\n  НЕВСТИГАЮЧІ:");
            foreach (var s in failing)
                sb.AppendLine($"    • {s.FullName} — {s.AverageGrade:F2}");
        }

        sb.AppendLine($"\n{line}");
        return sb.ToString();
    }

    /// <summary>Порівняння продуктивності string vs StringBuilder.</summary>
    public string ComparePerformance(int iterations)
    {
        if (iterations <= 0) iterations = 1000;

        // --- string конкатенація ---
        var swStr = Stopwatch.StartNew();
        string strResult = string.Empty;
        for (int i = 0; i < iterations; i++)
            strResult += "X";
        swStr.Stop();

        // --- StringBuilder ---
        var swSb = Stopwatch.StartNew();
        var sbResult = new StringBuilder();
        for (int i = 0; i < iterations; i++)
            sbResult.Append("X");
        _ = sbResult.ToString();
        swSb.Stop();

        // --- string.Join ---
        var swJoin = Stopwatch.StartNew();
        _ = string.Concat(Enumerable.Repeat("X", iterations));
        swJoin.Stop();

        long strMs   = swStr.ElapsedMilliseconds;
        long sbMs    = swSb.ElapsedMilliseconds;
        long joinMs  = swJoin.ElapsedMilliseconds;
        double ratio = sbMs > 0 ? (double)strMs / sbMs : (double)strMs;

        var report = new StringBuilder();
        report.AppendLine($"╔══════════════════════════════════════════════════════╗");
        report.AppendLine($"║  Порівняння продуктивності ({iterations} ітерацій)");
        report.AppendLine($"╠══════════════════════════════════════════════════════╣");
        report.AppendLine($"║  string +=       : {strMs,8} мс");
        report.AppendLine($"║  StringBuilder   : {sbMs,8} мс");
        report.AppendLine($"║  string.Concat   : {joinMs,8} мс");
        report.AppendLine($"╠══════════════════════════════════════════════════════╣");
        if (strMs > sbMs)
            report.AppendLine($"║  StringBuilder швидший у {ratio:F1}x раз(и)!");
        else
            report.AppendLine($"║  При малій кількості ітерацій різниця мінімальна.");
        report.AppendLine($"╚══════════════════════════════════════════════════════╝");
        return report.ToString();
    }
}

