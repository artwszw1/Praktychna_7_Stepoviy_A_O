using System;

namespace Praktuchna_7_Stepoviy.Shapes;

public class Triangle : Shape, IResizable, IDrawable
{
    private double _sideA;
    private double _sideB;
    private double _sideC;

    public double SideA
    {
        get => _sideA;
        set
        {
            if (value <= 0)
                throw new ArgumentException("Сторона має бути більшою за нуль.");
            _sideA = value;
        }
    }

    public double SideB
    {
        get => _sideB;
        set
        {
            if (value <= 0)
                throw new ArgumentException("Сторона має бути більшою за нуль.");
            _sideB = value;
        }
    }

    public double SideC
    {
        get => _sideC;
        set
        {
            if (value <= 0)
                throw new ArgumentException("Сторона має бути більшою за нуль.");
            _sideC = value;
        }
    }

    public Triangle(double a, double b, double c, string color) : base("Трикутник", color)
    {
        if (a + b <= c || a + c <= b || b + c <= a)
            throw new ArgumentException("Сторони не задовольняють нерівності трикутника.");
        SideA = a;
        SideB = b;
        SideC = c;
    }

    public override double CalculateArea()
    {
        double p = CalculatePerimeter() / 2.0;
        return Math.Sqrt(p * (p - SideA) * (p - SideB) * (p - SideC));
    }

    public override double CalculatePerimeter() => SideA + SideB + SideC;

    public override string GetDescription() => $"Трикутник зі сторонами {SideA:F2}, {SideB:F2}, {SideC:F2}";

    public void Resize(double factor)
    {
        if (factor <= 0)
            throw new ArgumentException("Коефіцієнт масштабування має бути більшим за нуль.");
        SideA *= factor;
        SideB *= factor;
        SideC *= factor;
    }

    public void Draw()
    {
        Console.WriteLine($"Малюємо Трикутник (сторони: {SideA:F2}, {SideB:F2}, {SideC:F2}, колір: {Color}):");
        Console.WriteLine("    /\\    ");
        Console.WriteLine("   /  \\   ");
        Console.WriteLine("  /____\\  ");
    }
}
