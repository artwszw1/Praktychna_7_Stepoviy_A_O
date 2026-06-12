using System;

namespace Praktuchna_7_Stepoviy.Shapes;

public class Square : Rectangle
{
    public double Side
    {
        get => Width;
        set
        {
            Width = value;
            Height = value;
        }
    }

    public Square(double side, string color) : base(side, side, color)
    {
        Name = "Квадрат";
    }

    public override string GetDescription() => $"Квадрат зі стороною {Side:F2}";
}
