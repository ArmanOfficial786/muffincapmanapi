namespace Security.Domain.Entities;

public class Application
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public string Desc { get; private set; }

    private readonly List<Module> _modules = new();
    [NotMapped]
    public IReadOnlyCollection<Module> Modules => _modules.AsReadOnly();

    public Application(string name, string desc)
    {
        Name = name;
        Desc = desc;
    }
}
