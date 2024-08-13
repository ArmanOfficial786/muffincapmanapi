namespace Shared.Application.Configuration;
public class AppConfig
{
    public string ApiKey { get; set; } = "";
    public string ApiURL { get; set; } = "";
    public string WebURL { get; set; } = "";
    public string FilePath { get; set; } = "";
    public string FileUploadTarget { get; set; } = "";
    public int OTPLength { get; set; }
    public string OTPLifeTime { get; set; } = "";
    public LifeTime FormattedOTPLifeTime => new(
        int.Parse(OTPLifeTime.Split(':')[0]),
        int.Parse(OTPLifeTime.Split(':')[1]),
        int.Parse(OTPLifeTime.Split(':')[2])
    );
    public string PasswordSetTokenLifeTime { get; set; } = "02:02:02";
    public LifeTime FormattedPasswordSetTokenLifeTime => new(
        int.Parse(PasswordSetTokenLifeTime.Split(':')[0]),
        int.Parse(PasswordSetTokenLifeTime.Split(':')[1]),
        int.Parse(PasswordSetTokenLifeTime.Split(':')[2])
    );
}

public class LifeTime
{
    public int Day { get; set; }
    public int Hour { get; set; }
    public int Minute { get; set; }
    public LifeTime(int day, int hour, int minute)
    {
        Day = day;
        Hour = hour;
        Minute = minute;
    }
}
