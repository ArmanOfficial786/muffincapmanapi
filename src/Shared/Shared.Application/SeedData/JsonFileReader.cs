using System.Text.Json;

public static class JsonFileReader<T> where T : class
{
    public static List<T>? Read(string filePath)
    {
        //try
        //{
            using FileStream fs = File.OpenRead(filePath);
            JsonSerializerOptions options = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
            return JsonSerializer.Deserialize<List<T>>(fs, options);
        //}
        //catch
        //{
        //    return new();
        //}
    }
}
