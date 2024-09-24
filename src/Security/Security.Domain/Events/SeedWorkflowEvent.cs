using Security.Domain.Entities;

namespace Security.Domain.Events;
public class SeedWorkflowEvent : INotification
{
    public List<ModuleEnum> Modules { get; set; }
    public User User { get; set; }
    public SeedWorkflowEvent(List<ModuleEnum> modules, User user)
    {
        Modules = modules;
        User = user;
    }
}
