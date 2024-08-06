namespace Workflow.Application.ViewModels;
public class WorkFlowStepActionViewModel
{
    public Guid Id { get; set; }
    public string Name { get; private set; }

    public bool HasRemarks { get; private set; }
    public bool HasDocument { get; private set; }
    public WorkFlowStepViewModel NextStep { get; private set; }
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public ActionType ActionType { get; private set; }

    public WorkFlowStepActionViewModel(Guid id, string name, WorkFlowStepViewModel nextStep)
    {
        Id = id;
        Name = name;
        NextStep = nextStep;
    }
    public class Mapping : Profile
    {
        public Mapping()
        {
            _ = CreateMap<WorkFlowStepAction, WorkFlowStepActionViewModel>();
        }
    }
}
