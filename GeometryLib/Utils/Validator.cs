using GeometryLib.Interfaces;

namespace GeometryLib.Utils;


/// <summary>
/// Статический класс, предоставляющий методы для проверки корректности параметров геометрических фигур.
/// </summary>
public static class Validator
{

    /// <summary>
    /// Проверяет радиус на корректность (должен быть больше нуля).
    /// </summary>
    /// <param name="radius">Радиус окружности.</param>
    /// <exception cref="ArgumentOutOfRangeException">Выбрасывается, если радиус меньше или равен нулю.</exception>
    internal static void EnsureValidRadius(double radius)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(radius);
    }


    /// <summary>
    /// Логическая проверка возможности существования треугольника по трем сторонам.
    /// </summary>
    /// <param name="a">Длина стороны A.</param>
    /// <param name="b">Длина стороны B.</param>
    /// <param name="c">Длина стороны C.</param>
    /// <returns>True, если треугольник с такими сторонами существует, иначе - false.</returns>
    public static bool IsValidTriangle(double a, double b, double c)
    {
        return a > 0 && b > 0 && c > 0 &&
               (a + b > c) && (a + c > b) && (b + c > a);
    }


    /// <summary>
    /// Метод-страж для конструктора треугольника. Гарантирует, что объект не будет создан с некорректными данными.
    /// </summary>
    /// <param name="a">Сторона A.</param>
    /// <param name="b">Сторона B.</param>
    /// <param name="c">Сторона C.</param>
    /// <exception cref="ArgumentOutOfRangeException">Выбрасывается, если хотя бы одна сторона меньше или равна нулю.</exception>
    /// <exception cref="ArgumentException">Выбрасывается, если сумма двух сторон меньше или равна третьей.</exception>
    internal static void EnsureValidTriangle(double a, double b, double c)
    {
        if (a <= 0 || b <= 0 || c <= 0)
        {
            throw new ArgumentOutOfRangeException("The sides must be greater than 0");
        }

        if (!IsValidTriangle(a, b, c))
        {
            throw new ArgumentException("The sum of two sides must be greater than the third");
        }
    }

    /// <summary>
    /// Проверяет объект фигуры на null.
    /// </summary>
    /// <param name="figure">Объект, реализующий интерфейс IFigure.</param>
    /// <exception cref="ArgumentNullException">Выбрасывается, если переданная фигура является null.</exception>
    public static void ThrowIfNull(IFigure figure)
    {
        ArgumentNullException.ThrowIfNull(figure);
    }
}