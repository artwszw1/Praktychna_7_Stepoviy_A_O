using System;
using System.Diagnostics;

using Praktuchna_7_Stepoviy.Models;

namespace Praktuchna_7_Stepoviy.Services;

public class PointClass
{
    public double X { get; set; }
    public double Y { get; set; }

    public PointClass(double x, double y)
    {
        X = x;
        Y = y;
    }
}

public class PerformanceTest
{
    public static string RunComparison(int size = 100000)
    {
        var sb = new System.Text.StringBuilder();
        sb.AppendLine($"=== ПОРІВНЯННЯ ПРОДУКТИВНОСТІ: КЛАСИ VS СТРУКТУРИ (Елементів: {size}) ===");
        sb.AppendLine();

        // 1. Тест виділення пам'яті та ініціалізації для Point (Структ)
        GC.Collect();
        GC.WaitForPendingFinalizers();
        long memBeforeStruct = GC.GetTotalMemory(true);
        var sw = Stopwatch.StartNew();

        Point[] structArray = new Point[size];
        for (int i = 0; i < size; i++)
        {
            structArray[i] = new Point(i, i * 2);
        }
        sw.Stop();
        long timeStructAlloc = sw.ElapsedMilliseconds;
        long memAfterStruct = GC.GetTotalMemory(true);
        long memUsedStruct = memAfterStruct - memBeforeStruct;

        // 2. Тест виділення пам'яті та ініціалізації для PointClass (Клас)
        GC.Collect();
        GC.WaitForPendingFinalizers();
        long memBeforeClass = GC.GetTotalMemory(true);
        sw.Restart();

        PointClass[] classArray = new PointClass[size];
        for (int i = 0; i < size; i++)
        {
            classArray[i] = new PointClass(i, i * 2);
        }
        sw.Stop();
        long timeClassAlloc = sw.ElapsedMilliseconds;
        long memAfterClass = GC.GetTotalMemory(true);
        long memUsedClass = memAfterClass - memBeforeClass;

        sb.AppendLine("1. Виділення пам'яті та ініціалізація:");
        sb.AppendLine($"   • СТРУКТУРИ (Point struct)       : {timeStructAlloc} ms | Використано пам'яті: {memUsedStruct / 1024.0:F2} KB");
        sb.AppendLine($"   • КЛАСИ (PointClass class)       : {timeClassAlloc} ms | Використано пам'яті: {memUsedClass / 1024.0:F2} KB");
        sb.AppendLine($"   -> Структури швидші в {(double)timeClassAlloc / (timeStructAlloc == 0 ? 1 : timeStructAlloc):F2} разів.");
        sb.AppendLine($"   -> Економія пам'яті структурами : {(memUsedClass - memUsedStruct) / 1024.0:F2} KB");
        sb.AppendLine();

        // 3. Тест читання/обробки елементів (додавання координат)
        sw.Restart();
        double sumStructX = 0;
        double sumStructY = 0;
        for (int i = 0; i < size; i++)
        {
            sumStructX += structArray[i].X;
            sumStructY += structArray[i].Y;
        }
        sw.Stop();
        long timeStructProcess = sw.ElapsedMilliseconds;

        sw.Restart();
        double sumClassX = 0;
        double sumClassY = 0;
        for (int i = 0; i < size; i++)
        {
            sumClassX += classArray[i].X;
            sumClassY += classArray[i].Y;
        }
        sw.Stop();
        long timeClassProcess = sw.ElapsedMilliseconds;

        sb.AppendLine("2. Операції читання та сумування:");
        sb.AppendLine($"   • СТРУКТУРИ (Point struct)       : {timeStructProcess} ms");
        sb.AppendLine($"   • КЛАСИ (PointClass class)       : {timeClassProcess} ms");
        sb.AppendLine($"   -> Обробка структур швидша в {(double)timeClassProcess / (timeStructProcess == 0 ? 1 : timeStructProcess):F2} разів (завдяки локальності даних в кеші).");
        sb.AppendLine();

        return sb.ToString();
    }
}
