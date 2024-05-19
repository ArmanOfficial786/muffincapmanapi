namespace Workflow.Domain.Entities.Setup;
public class WorkFlowSetup : AuditableEntity
{
    public Module Module { get; private set; }

    private readonly List<WorkFlowStep> _steps = new();
    public IReadOnlyCollection<WorkFlowStep> Steps => _steps.AsReadOnly();

    public WorkFlowSetup( Module module, User? entryBy)
    { 
        Module = module; 
        base.SetEntry(entryBy);
    }

#pragma warning disable CS8618
    private WorkFlowSetup() { }

    public void AddStep(WorkFlowStep step)
    {
        _steps.Add(step);
    }

}
