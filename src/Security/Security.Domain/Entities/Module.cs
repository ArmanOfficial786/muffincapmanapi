namespace Security.Domain.Entities;

public class Module
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public DateTime FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    public Guid ApplicationId { get; set; } 
    public Application Application { get; set; }
    public List<ModulePermission>? Functions { get; set; }
    public Guid? MenuId { get; set; }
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
