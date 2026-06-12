using System;

namespace Praktuchna_7_Stepoviy.Models;

public readonly struct ComplexNumber : IEquatable<ComplexNumber>
{
    public double Real { get; }
    public double Imaginary { get; }

    public ComplexNumber(double real, double imaginary)
    {
        Real = real;
        Imaginary = imaginary;
    }

    public bool Equals(ComplexNumber other)
    {
        return Math.Abs(Real - other.Real) < 0.0001 && Math.Abs(Imaginary - other.Imaginary) < 0.0001;
    }

    public override bool Equals(object obj)
    {
        return obj is ComplexNumber other && Equals(other);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Real, Imaginary);
    }

    public override string ToString()
    {
        if (Imaginary >= 0)
            return $"{Real:F2} + {Imaginary:F2}i";
        return $"{Real:F2} - {Math.Abs(Imaginary):F2}i";
    }

    public static bool operator ==(ComplexNumber left, ComplexNumber right) => left.Equals(right);
    public static bool operator !=(ComplexNumber left, ComplexNumber right) => !left.Equals(right);

    public static ComplexNumber operator +(ComplexNumber left, ComplexNumber right) =>
        new ComplexNumber(left.Real + right.Real, left.Imaginary + right.Imaginary);

    public static ComplexNumber operator -(ComplexNumber left, ComplexNumber right) =>
        new ComplexNumber(left.Real - right.Real, left.Imaginary - right.Imaginary);

    public static ComplexNumber operator *(ComplexNumber left, ComplexNumber right) =>
        new ComplexNumber(
            left.Real * right.Real - left.Imaginary * right.Imaginary,
            left.Real * right.Imaginary + left.Imaginary * right.Real
        );
}
