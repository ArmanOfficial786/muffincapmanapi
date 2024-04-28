namespace Shared.Application.Configuration;
public class AppConfig
{
    public string ApiKey { get; set; } = "";
    public string Issuer { get; set; } = "";
    public string Audience { get; set; } = "";
    public string FilePath { get; set; } = "";
    public string SeedFilePath { get; set; } = "";
}
