using System;

namespace Praktuchna_7_Stepoviy.Shapes;

public class Rectangle : Shape, IResizable, IDrawable
{
    private double _width;
    private double _height;

    public double Width
    {
        get => _width;
        set
        {
            if (value <= 0)
                throw new ArgumentException("Ширина має бути більшою за нуль.");
            _width = value;
        }
    }

    public double Height
    {
        get => _height;
        set
        {
            if (value <= 0)
                throw new ArgumentException("Висота має бути більшою за нуль.");
            _height = value;
        }
    }

    public Rectangle(double width, double height, string color) : base("Прямокутник", color)
    {
        Width = width;
        Height = height;
    }

    public override double CalculateArea() => Width * Height;

    public override double CalculatePerimeter() => 2.0 * (Width + Height);

    public override string GetDescription() => $"Прямокутник {Width:F2}x{Height:F2}";

    public void Resize(double factor)
    {
        if (factor <= 0)
            throw new ArgumentException("Коефіцієнт масштабування має бути більшим за нуль.");
        Width *= factor;
        Height *= factor;
    }

    public void Draw()
    {
        Console.WriteLine($"Малюємо Прямокутник (ширина: {Width:F2}, висота: {Height:F2}, колір: {Color}):");
        Console.WriteLine("┌" + new string('─', 8) + "┐");
        Console.WriteLine("│        │");
        Console.WriteLine("└" + new string('─', 8) + "┘");
    }
}
