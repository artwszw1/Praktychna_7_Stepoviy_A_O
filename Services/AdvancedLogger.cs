using System.Text;

namespace Praktuchna_7_Stepoviy.Services;

/// <summary>
/// Розширений логер системи на базі StringBuilder.
/// ПР №3: Log, SaveToFile, GetLogsByLevel, Clear, GetLast.
/// </summary>
public class AdvancedLogger
{
    private readonly StringBuilder _log = new();
    private readonly List<(DateTime Time, string Level, string Message)> _entries = new();

    public int EntryCount => _entries.Count;

    // ── Рівні логування ───────────────────────────────────────────────────
    public static class Levels
    {
        public const string Info    = "INFO";
        public const string Warning = "WARN";
        public const string Error   = "ERROR";
        public const string Debug   = "DEBUG";
    }

    /// <summary>Записує повідомлення у лог.</summary>
    public void Log(string level, string message)
    {
        if (string.IsNullOrWhiteSpace(level))
            throw new ArgumentException("Рівень логування не може бути порожнім.");
        if (string.IsNullOrWhiteSpace(message))
            throw new ArgumentException("Повідомлення не може бути порожнім.");

        level = level.ToUpperInvariant();
        var now = DateTime.Now;
        _entries.Add((now, level, message));

        _log.Append('[')
            .Append(now.ToString("yyyy-MM-dd HH:mm:ss"))
            .Append("] [")
            .Append(level.PadRight(5))
            .Append("] ")
            .AppendLine(message);
    }

    // Допоміжні скорочення
    public void Info(string message)    => Log(Levels.Info,    message);
    public void Warning(string message) => Log(Levels.Warning, message);
    public void Error(string message)   => Log(Levels.Error,   message);
    public void Debug(string message)   => Log(Levels.Debug,   message);

    /// <summary>Повертає записи певного рівня.</summary>
    public string GetLogsByLevel(string level)
    {
        if (string.IsNullOrWhiteSpace(level)) return GetFullLog();

        level = level.ToUpperInvariant();
        var filtered = _entries.Where(e => e.Level == level).ToList();

        if (filtered.Count == 0) return $"(Записів рівня {level} не знайдено)";

        var sb = new StringBuilder();
        sb.AppendLine($"=== Записи рівня [{level}] ({filtered.Count} шт.) ===");
        foreach (var (time, lvl, msg) in filtered)
            sb.AppendLine($"[{time:HH:mm:ss}] {msg}");
        return sb.ToString();
    }

    /// <summary>Повертає останні N записів.</summary>
    public string GetLast(int count)
    {
        if (count <= 0) return string.Empty;
        var last = _entries.TakeLast(count).ToList();

        var sb = new StringBuilder();
        sb.AppendLine($"=== Останні {last.Count} записів ===");
        foreach (var (time, level, msg) in last)
            sb.AppendLine($"[{time:HH:mm:ss}] [{level,-5}] {msg}");
        return sb.ToString();
    }

    /// <summary>Повертає повний лог.</summary>
    public string GetFullLog()
    {
        if (_entries.Count == 0) return "(Лог порожній)";

        var header = new StringBuilder();
        header.AppendLine("╔══════════════════════════════════════════════════════════════════╗");
        header.AppendLine($"║  СИСТЕМНИЙ ЛОГ | Записів: {_entries.Count,-40}║");

        // Підрахунок по рівнях
        var byLevel = _entries.GroupBy(e => e.Level)
                              .ToDictionary(g => g.Key, g => g.Count());
        foreach (var (lvl, cnt) in byLevel)
            header.AppendLine($"║    {lvl,-8}: {cnt,-55}║");

        header.AppendLine("╠══════════════════════════════════════════════════════════════════╣");
        header.Append(_log);
        header.AppendLine("╚══════════════════════════════════════════════════════════════════╝");
        return header.ToString();
    }

    /// <summary>Зберігає лог у файл.</summary>
    public void SaveToFile(string path = "system_log.txt")
    {
        if (string.IsNullOrWhiteSpace(path))
            throw new ArgumentException("Шлях до файлу не може бути порожнім.");
        File.WriteAllText(path, GetFullLog(), Encoding.UTF8);
        Console.WriteLine($"  Лог збережено: '{path}' ({_entries.Count} записів).");
    }

    /// <summary>Очищає лог.</summary>
    public void Clear()
    {
        _log.Clear();
        _entries.Clear();
    }
}

