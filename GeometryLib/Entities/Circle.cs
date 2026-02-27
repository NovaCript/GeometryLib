using GeometryLib.Interfaces;
using GeometryLib.Utils;

namespace GeometryLib.Entities;


/// <summary>
/// Представляет геометрическую фигуру "Круг".
/// Класс имеет уровень доступа internal, так как создание экземпляров предполагается через фабричные методы GeometryService.
/// </summary>
internal class Circle : IFigure
{

    /// <summary>
    /// Радиус круга.
    /// </summary>
    private double Radius { get; }


    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="Circle"/>.
    /// </summary>
    /// <param name="radius">Радиус круга. Должен быть положительным числом.</param>
    /// <exception cref="ArgumentOutOfRangeException">Выбрасывается, если радиус меньше или равен нулю.</exception>
    public Circle(double radius)
    {
        Validator.EnsureValidRadius(radius);
        this.Radius = radius;
    }


    /// <summary>
    /// Вычисляет площадь круга по формуле πr².
    /// </summary>
    /// <returns>Площадь круга в виде числа с плавающей запятой (double).</returns>
    public double CalculateArea()
    {
        return Math.PI * Math.Pow(Radius, 2);
    }
}