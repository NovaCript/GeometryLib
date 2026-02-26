using GeometryLib.Entities;
using GeometryLib.Interfaces;
using GeometryLib.Utils;

namespace GeometryLib.Services;


/// <summary>
/// Основной сервис библиотеки для работы с геометрическими фигурами.
/// Предоставляет методы для создания фигур и централизованного вычисления их площади.
/// </summary>
public class GeometryService
{

    /// <summary>
    /// Создает экземпляр круга.
    /// </summary>
    /// <param name="radius">Радиус круга (должен быть > 0).</param>
    /// <returns>Объект, реализующий интерфейс <see cref="IFigure"/>.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Выбрасывается при некорректном радиусе.</exception>
    public IFigure CreateCircle(double radius)
    {
        return new Circle(radius);
    }


    /// <summary>
    /// Создает экземпляр треугольника по трем сторонам.
    /// </summary>
    /// <param name="A">Длина стороны A.</param>
    /// <param name="B">Длина стороны B.</param>
    /// <param name="C">Длина стороны C.</param>
    /// <returns>Объект, реализующий интерфейс <see cref="IFigure"/>.</returns>
    /// <exception cref="ArgumentException">Выбрасывается, если треугольник с такими сторонами не существует.</exception>
    public IFigure CreateTriangle(double A, double B, double C)
    {
        return new Triangle(A, B, C);
    }

    /// <summary>
    /// Вычисляет площадь переданной фигуры. 
    /// Реализует требование ТЗ по вычислению площади без знания типа фигуры на этапе компиляции.
    /// </summary>
    /// <param name="figure">Геометрическая фигура, реализующая <see cref="IFigure"/>.</param>
    /// <returns>Площадь фигуры.</returns>
    /// <exception cref="ArgumentNullException">Выбрасывается, если переданный объект равен null.</exception>
    public double CalculateAreaFigure(IFigure figure)
    {
        Validator.FigureIsNull(figure);
        return figure.CalculateArea();
    }
}