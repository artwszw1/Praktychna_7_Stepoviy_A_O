using System;

namespace Praktuchna_7_Stepoviy.Shapes;

public class Circle : Shape, IResizable, IDrawable
{
    private double _radius;

    public double Radius
    {
        get => _radius;
        set
        {
            if (value <= 0)
                throw new ArgumentException("Радіус має бути більшим за нуль.");
            _radius = value;
        }
    }

    public Circle(double radius, string color) : base("Коло", color)
    {
        Radius = radius;
    }

    public override double CalculateArea()
    {
        return Math.PI * Radius * Radius;
    }

    public override double CalculatePerimeter()
    {
        return 2.0 * Math.PI * Radius;
    }

    public override string GetDescription()
    {
        return $"Коло радіусом {Radius:F2}";
    }

    public void Resize(double factor)
    {
        if (factor <= 0)
            throw new ArgumentException("Коефіцієнт масштабування має бути більшим за нуль.");
        Radius *= factor;
    }

    public void Draw()
    {
        Console.WriteLine($"Малюємо Коло (радіус: {Radius:F2}, колір: {Color}):");
        Console.WriteLine("   ***   ");
        Console.WriteLine("  *   *  ");
        Console.WriteLine(" *     * ");
        Console.WriteLine("  *   *  ");
        Console.WriteLine("   ***   ");
    }
}
