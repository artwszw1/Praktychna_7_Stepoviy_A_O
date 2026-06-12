using System;
using System.Text;
using System.Linq;
using System.Collections.Generic;

using Praktuchna_7_Stepoviy.Models;

namespace Praktuchna_7_Stepoviy.Services;

/// <summary>
/// Варіант 10 — Аналізатор частоти слів.
/// Аналізує текст студентських нотаток та ПІБ у групі,
/// будує статистику частоти слів, топ-слова та текстову «хмару».
/// </summary>
public class WordFrequencyAnalyzer
{
    // Стоп-слова, які не враховуються в аналізі
    private static readonly HashSet<string> StopWords = new(StringComparer.OrdinalIgnoreCase)
    {
        "і", "й", "та", "або", "але", "що", "як", "це", "у", "в", "на", "до",
        "з", "із", "за", "від", "по", "при", "під", "над", "між", "через",
        "не", "є", "це", "він", "вона", "вони", "ми", "ви", "я",
        "the", "a", "an", "and", "or", "but", "is", "are", "was", "were"
    };

    /// <summary>Аналіз частоти слів у тексті. Повертає словник слово→кількість.</summary>
    public Dictionary<string, int> Analyze(string text)
    {
        var freq = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        if (string.IsNullOrWhiteSpace(text)) return freq;

        // Розбиваємо на слова (лише літери та цифри)
        var words = System.Text.RegularExpressions.Regex
            .Matches(text, @"[\p{L}\p{N}]+")
            .Select(m => m.Value.ToLowerInvariant())
            .Where(w => w.Length > 1 && !StopWords.Contains(w));

        foreach (var word in words)
        {
            if (freq.TryGetValue(word, out int count))
                freq[word] = count + 1;
            else
                freq[word] = 1;
        }
        return freq;
    }

    /// <summary>Топ N найчастіших слів у вигляді форматованого рядка.</summary>
    public string TopWords(string text, int count = 10)
    {
        var freq = Analyze(text);
        if (freq.Count == 0) return "(Текст не містить значущих слів)";

        var top = freq.OrderByDescending(kv => kv.Value)
                      .ThenBy(kv => kv.Key)
                      .Take(count)
                      .ToList();

        var sb = new StringBuilder();
        sb.AppendLine($"  Топ-{Math.Min(count, top.Count)} слів:");
        sb.AppendLine($"  {"Слово",-25} {"К-сть",6}  {"Частка",8}");
        sb.AppendLine($"  {new string('-', 45)}");

        int total = freq.Values.Sum();
        int rank  = 1;
        foreach (var (word, cnt) in top)
        {
            double pct = total > 0 ? (double)cnt / total * 100 : 0;
            sb.AppendLine($"  {rank++,-3}. {word,-22} {cnt,6}  {pct,7:F1}%");
        }
        sb.AppendLine($"  {new string('-', 45)}");
        sb.AppendLine($"  Унікальних слів: {freq.Count}  |  Загалом: {total}");
        return sb.ToString();
    }

    /// <summary>Аналіз по всій групі — нотатки + ПІБ всіх студентів.</summary>
    public string AnalyzeGroup(StudentGroup group)
    {
        var students = group.GetAllStudents();
        if (students.Count == 0) return "Група порожня.";

        // Збираємо весь текст групи
        var sb = new StringBuilder();
        var combined = new StringBuilder();

        sb.AppendLine("╔══════════════════════════════════════════════════════════════╗");
        sb.AppendLine($"║  ЧАСТОТНИЙ АНАЛІЗ ГРУПИ: {group.GroupName,-38}║");
        sb.AppendLine("╠══════════════════════════════════════════════════════════════╣");

        // Аналіз по кожному студенту
        foreach (var s in students)
        {
            string studentText = $"{s.FullName} {s.Notes}";
            combined.Append(studentText).Append(' ');

            var freq = Analyze(studentText);
            if (freq.Count == 0) continue;

            sb.AppendLine($"║  {s.FullName,-60}║");
            var top3 = freq.OrderByDescending(kv => kv.Value).Take(3)
                           .Select(kv => $"{kv.Key}({kv.Value})");
            sb.AppendLine($"║    Топ-3: {string.Join(", ", top3),-53}║");
        }

        // Загальний аналіз
        sb.AppendLine("╠══════════════════════════════════════════════════════════════╣");
        sb.AppendLine("║  ЗАГАЛЬНА СТАТИСТИКА ГРУПИ:                                  ║");
        sb.AppendLine(TopWords(combined.ToString(), 10)
            .Split('\n')
            .Select(l => $"║  {l,-62}║")
            .Aggregate(new StringBuilder(), (acc, l) => acc.AppendLine(l))
            .ToString());
        sb.AppendLine("╚══════════════════════════════════════════════════════════════╝");

        return sb.ToString();
    }

    /// <summary>Текстова «хмара слів» (ASCII-art).</summary>
    public string BuildWordCloud(string text)
    {
        var freq = Analyze(text);
        if (freq.Count == 0) return "(Немає даних для хмари слів)";

        var top = freq.OrderByDescending(kv => kv.Value).Take(20).ToList();
        int maxCount = top.First().Value;

        var sb = new StringBuilder();
        sb.AppendLine("  +--------------- ХМАРА СЛІВ ---------------+");

        foreach (var (word, cnt) in top)
        {
            // Нормалізуємо розмір: 1–5 зірочок
            int stars = (int)Math.Ceiling((double)cnt / maxCount * 5);
            string bar = new string('*', stars) + new string('-', 5 - stars);
            sb.AppendLine($"  |  {bar}  {word,-20} x {cnt,-6}|");
        }

        sb.AppendLine("  +------------------------------------------+");
        return sb.ToString();
    }

    /// <summary>Порівняння лексичного «портрету» двох студентів.</summary>
    public string CompareStudents(Student a, Student b)
    {
        var freqA = Analyze($"{a.FullName} {a.Notes}");
        var freqB = Analyze($"{b.FullName} {b.Notes}");

        // Спільні слова
        var common = freqA.Keys
            .Intersect(freqB.Keys, StringComparer.OrdinalIgnoreCase)
            .ToList();

        var sb = new StringBuilder();
        sb.AppendLine($"  Порівняння лексики студентів:");
        sb.AppendLine($"  A: {a.FullName}");
        sb.AppendLine($"  B: {b.FullName}");
        sb.AppendLine($"  {new string('-', 50)}");
        sb.AppendLine($"  Унікальних слів A: {freqA.Count}");
        sb.AppendLine($"  Унікальних слів B: {freqB.Count}");
        sb.AppendLine($"  Спільних слів    : {common.Count}");

        if (common.Count > 0)
        {
            sb.AppendLine($"  Спільні: {string.Join(", ", common.Take(10))}");
        }

        // Індекс Жаккара
        int union = freqA.Keys.Union(freqB.Keys, StringComparer.OrdinalIgnoreCase).Count();
        double jaccard = union > 0 ? (double)common.Count / union * 100 : 0;
        sb.AppendLine($"  Схожість (Жаккар): {jaccard:F1}%");

        return sb.ToString();
    }
}
