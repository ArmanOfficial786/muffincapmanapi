namespace Security.Domain.Entities;

public class Application
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Desc { get; set; }

    public List<AppModule> Modules { get; set; } = new List<AppModule>();

    public Application(string name, string desc)
    {
        Name = name;
        Desc = desc;
    }
}
