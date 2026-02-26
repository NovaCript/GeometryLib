using GeometryLib.Interfaces;
using GeometryLib.Utils;

namespace GeometryLib.Entities;


/// <summary>
/// Представляет геометрическую фигуру "Треугольник".
/// Класс имеет уровень доступа internal, создание экземпляров рекомендуется через GeometryService.
/// </summary>
internal class Triangle : IFigure
{
    /// <summary> Сторона A. </summary>
    private double A { get; }

    /// <summary> Сторона B. </summary>
    private double B { get; }

    /// <summary> Сторона C. </summary>
    private double C { get; }


    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="Triangle"/>.
    /// </summary>
    /// <param name="a">Длина стороны A.</param>
    /// <param name="b">Длина стороны B.</param>
    /// <param name="c">Длина стороны C.</param>
    /// <exception cref="ArgumentOutOfRangeException">Выбрасывается, если стороны меньше или равны 0.</exception>
    /// <exception cref="ArgumentException">Выбрасывается, если из данных сторон невозможно составить треугольник.</exception>
    public Triangle(double a, double b, double c)
    {
        Validator.EnsureValidTriangle(a, b, c);
        this.A = a;
        this.B = b;
        this.C = c;

    }


    /// <summary>
    /// Вычисляет площадь треугольника по трем сторонам, используя формулу Герона.
    /// </summary>
    /// <returns>Площадь треугольника в виде числа с плавающей запятой (double).</returns>
    public double CalculateArea()
    {
        double p = (A + B + C) / 2.0;
        return Math.Sqrt(p * (p - A) * (p - B) * (p - C));

    }
}