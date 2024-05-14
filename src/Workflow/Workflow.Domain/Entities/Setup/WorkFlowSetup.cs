using Security.Domain.Entities.BaseEntities;

namespace Workflow.Domain.Entities.Setup;
public class WorkFlowSetup : AuditableEntity
{
    public Module Module { get; private set; }

    public List<WorkFlowStep> Steps { get; private set; }

    public WorkFlowSetup(Guid id, Module module, List<WorkFlowStep> steps)
    {
        Id = id;
        Module = module;
        Steps = steps;
    }

#pragma warning disable CS8618
    private WorkFlowSetup() { }
}
