using System;

namespace Praktuchna_7_Stepoviy.Shapes;

public abstract class Shape : IPrintable
{
    public string Name { get; set; } = string.Empty;
    public string Color { get; set; } = string.Empty;

    protected Shape(string name, string color)
    {
        Name = name;
        Color = color;
    }

    public virtual double CalculateArea()
    {
        return 0;
    }

    public virtual double CalculatePerimeter()
    {
        return 0;
    }

    public abstract string GetDescription();

    public string GetPrintInfo()
    {
        return $"[Фігура: {Name}, Колір: {Color}, Опис: {GetDescription()}, Площа: {CalculateArea():F2}, Периметр: {CalculatePerimeter():F2}]";
    }
}
