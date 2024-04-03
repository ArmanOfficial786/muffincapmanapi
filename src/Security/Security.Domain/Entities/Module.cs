namespace Security.Domain.Entities;

public class AppModule(Application application, string applicationId, string name, string description, DateTime fromDate, string menuId)
{
    public Guid Id { get; set; }
    public string Name { get; set; } = name;
    public string Description { get; set; } = description;
    public DateTime FromDate { get; set; } = fromDate;
    public DateTime? ToDate { get; set; }
    public Guid ApplicationId { get; set; } = Guid.Parse(applicationId);
    public Application Application { get; set; } = application;
    public List<AppModulePermission>? AppModulePermissions { get; set; }
    public Guid? MenuId { get; set; } = Guid.Parse(menuId);
    public Menu? Menu { get; set; }
    public List<Role>? Roles { get; set; }

    public Module(Application application,  string name, string description, DateTime fromDate, string menuId)
    {
        Application = application;
        Name = name;
        Description = description;
        FromDate = fromDate;
        ToDate = null;
        ApplicationId = Guid.NewGuid();
        MenuId = Guid.Parse(menuId);
    }
}
