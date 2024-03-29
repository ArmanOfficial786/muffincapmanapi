namespace Api.Client;
public class WeatherForecast
{
    public void fn(int i)
    {
        var y = i;
        Console.WriteLine(y);
        return;
    }

    public DateOnly Date { get; set; }

    public int TemperatureC { get; set; }

    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);

    public string? Summary { get; set; }
}
