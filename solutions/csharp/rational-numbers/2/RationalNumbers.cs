using System;

public static class RealNumberExtension
{
    public static double Expreal(this int realNumber, RationalNumber r) => r.Expreal(realNumber);
}

public struct RationalNumber
{
    public int Numerator { get; } = 0;
    public int Denominator { get; } = 1;

    public RationalNumber(int numerator, int denominator)
    {
        if (denominator < 0)
        {
            numerator = -numerator;
            denominator = -denominator;
        }

        int gcd = Gcd(Math.Abs(numerator), denominator);
        Numerator = numerator / gcd;
        Denominator = denominator / gcd;
    }

    public static RationalNumber operator +(RationalNumber r1, RationalNumber r2) =>
        new RationalNumber(r1.Numerator * r2.Denominator + r2.Numerator * r1.Denominator, r1.Denominator * r2.Denominator);

    public static RationalNumber operator -(RationalNumber r1, RationalNumber r2) =>
        new RationalNumber(r1.Numerator * r2.Denominator - r2.Numerator * r1.Denominator, r1.Denominator * r2.Denominator);

    public static RationalNumber operator *(RationalNumber r1, RationalNumber r2) =>
        new RationalNumber(r1.Numerator * r2.Numerator, r1.Denominator * r2.Denominator);

    public static RationalNumber operator /(RationalNumber r1, RationalNumber r2) =>
        new RationalNumber(r1.Numerator * r2.Denominator, r1.Denominator * r2.Numerator);

    public RationalNumber Abs() =>
        new RationalNumber(Math.Abs(Numerator), Denominator);

    public RationalNumber Reduce() => this;

    public RationalNumber Exprational(int power) =>
        power >= 0
            ? new RationalNumber((int)Math.Pow(Numerator, power), (int)Math.Pow(Denominator, power))
            : new RationalNumber((int)Math.Pow(Denominator, -power), (int)Math.Pow(Numerator, -power));

    public double Expreal(int baseNumber) =>
        Math.Pow(Math.Pow(baseNumber, Numerator), 1.0 / Denominator);

    private static int Gcd(int a, int b)
    {
        while (b != 0)
        {
            int temp = b;
            b = a % b;
            a = temp;
        }
        return a;
    }
}
