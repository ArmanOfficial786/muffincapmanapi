namespace Security.Domain.Entities;

public class AppModule
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public DateTime FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    public Application Application { get; set; }
    public List<AppModulePermission>? AppModulePermissions { get; set; }
    public Menu? Menu { get; set; }
    public List<Role>? Roles { get; set; }

    private AppModule(Application application, string name, string description, DateTime fromDate)
    {
        Application = application;
        Name = name;
        Description = description;
        FromDate = fromDate;
    }
}
