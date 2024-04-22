namespace Security.Domain.Entities;

public class Module
{
    public Guid Id { get; private set; }
    public Guid ApplicationId { get; private set; }
    public Application Application { get; private set; }
    public string Name { get; private set; }
    public string Description { get; private set; }
    public DateTime FromDate { get; private set; }
    public DateTime? ToDate { get; private set; }
    public Guid? MenuId { get; private set; }
    public Menu? Menu { get; private set; }

    private readonly List<Role> _roles = new();
    [NotMapped]
    public IReadOnlyCollection<Role> Roles => _roles.AsReadOnly();

    private readonly List<ModulePermission> _ModulePermissions = new();
    [NotMapped]
    public IReadOnlyCollection<ModulePermission> ModulePermissions => _ModulePermissions.AsReadOnly();

    private Module(Application application, string name, string description, DateTime fromDate)
    {
        Application = application;
        Name = name;
        Description = description;
        FromDate = fromDate;
    }

#pragma warning disable CS8618
    private Module() { }
}
