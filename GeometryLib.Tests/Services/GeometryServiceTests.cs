using GeometryLib.Services;
using Xunit;

namespace GeometryLib.Tests.Services;

public class GeometryServiceTests
{
    private readonly GeometryService _service = new();

    [Fact]
    public void CalculateAreaFigure_CircleWithRadius5_ReturnsCorrectArea()
    {
        var circle = _service.CreateCircle(5);
        double expected = Math.PI * 25; // Ожидаем результат: pi * r^2
        
        var result = _service.CalculateAreaFigure(circle);
        
        // Сравниваем результат result с ожидаемым
        Assert.Equal(expected, result, precision: 10);
    }

    [Fact]
    public void CreateCircle_RadiusZero_ThrowException()
    {
        // проверка на невозможность создания круга с радиусом 0
        Assert.ThrowsAny<ArgumentOutOfRangeException>(() => _service.CreateCircle(0));
    }

    [Fact]
    public void CreateCircle_NegativeRadius_ThrowException()
    {
        Assert.ThrowsAny<ArgumentOutOfRangeException>(() => _service.CreateCircle(-5));
    }

    [Theory]
    [InlineData(1, Math.PI)]
    [InlineData(0.5, Math.PI * 0.25)]
    public void CalculateAreaFigure_VariousRadii_ReturnsCorrectArea(
        double radius, double expected)
    {
        var circle = _service.CreateCircle(radius);
        
        var result = _service.CalculateAreaFigure(circle);
        
        Assert.Equal(expected, result, precision: 10);
    }

    [Fact]
    public void CalculateAreaFigure_Triangle3_4_5_ReturnsCorrectArea6()
    {
        var triangle = _service.CreateTriangle(3, 4, 5);
        double expected = 6;
        var result = _service.CalculateAreaFigure(triangle);
        
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData(0, 5, 5)] // нулевая сторона
    [InlineData(-1, 2, 2)] // отрицательная сторона
    [InlineData(1, 1, 10)] // невозможный треугольник
    public void CreateTriangle_InvalidSides_ThrowExeption(double a, double b,
        double c)
    {
        Assert.ThrowsAny<ArgumentException>(() => _service.CreateTriangle(a, b, c));
    }
    
}