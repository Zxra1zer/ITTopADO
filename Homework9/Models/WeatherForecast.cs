namespace Homework9.Models;

public class WeatherForecast
{
    public int Id { get; set; }
    public string City { get; set; } = string.Empty;
    public int TemperatureC { get; set; }
    public string Summary { get; set; } = string.Empty;
    public DateTime UpdatedAt { get; set; }
}
