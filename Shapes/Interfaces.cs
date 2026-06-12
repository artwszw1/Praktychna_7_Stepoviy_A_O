namespace Praktuchna_7_Stepoviy.Shapes;

public interface IResizable
{
    void Resize(double factor);
}

public interface IDrawable
{
    void Draw();
}

public interface IPrintable
{
    string GetPrintInfo();
}
