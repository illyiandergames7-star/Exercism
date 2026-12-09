using System;

public struct ComplexNumber
{
    private readonly double _real;
    private readonly double _imaginary;

    public ComplexNumber(double real, double imaginary)
    {
        _real = real;
        _imaginary = imaginary;
    }

    public double Real() => _real;

    public double Imaginary() => _imaginary;

    public ComplexNumber Mul(ComplexNumber other) =>
        new ComplexNumber(
            _real * other._real - _imaginary * other._imaginary,
            _imaginary * other._real + _real * other._imaginary);

    public ComplexNumber Mul(double other) =>
        new ComplexNumber(_real * other, _imaginary * other);

    public ComplexNumber Add(ComplexNumber other) =>
        new ComplexNumber(_real + other._real, _imaginary + other._imaginary);

    public ComplexNumber Add(double other) =>
        new ComplexNumber(_real + other, _imaginary);

    public ComplexNumber Sub(ComplexNumber other) =>
        new ComplexNumber(_real - other._real, _imaginary - other._imaginary);

    public ComplexNumber Sub(double other) =>
        new ComplexNumber(_real - other, _imaginary);

    public ComplexNumber Div(ComplexNumber other)
    {
        double denominator = other._real * other._real + other._imaginary * other._imaginary;
        return new ComplexNumber(
            (_real * other._real + _imaginary * other._imaginary) / denominator,
            (_imaginary * other._real - _real * other._imaginary) / denominator);
    }

    public ComplexNumber Div(double other) =>
        new ComplexNumber(_real / other, _imaginary / other);

    public double Abs() =>
        Math.Sqrt(_real * _real + _imaginary * _imaginary);

    public ComplexNumber Conjugate() =>
        new ComplexNumber(_real, -_imaginary);

    public ComplexNumber Exp() =>
        new ComplexNumber(
            Math.Exp(_real) * Math.Cos(_imaginary),
            Math.Exp(_real) * Math.Sin(_imaginary));
}