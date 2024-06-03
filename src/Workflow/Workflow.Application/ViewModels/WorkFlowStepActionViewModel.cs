namespace Workflow.Application.ViewModels;
public class WorkFlowStepActionViewModel
{
    public string Name { get; private set; }

    public bool HasRemarks { get; private set; }
    public bool HasDocument { get; private set; }
    public WorkFlowStepViewModel NextStep { get; private set; }
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public ActionType ActionType { get; private set; }

    public WorkFlowStepActionViewModel(string name, WorkFlowStepViewModel nextStep)
    {
        Name = name;
        NextStep = nextStep;
    }
    public class Mapping : Profile
    {
        public Mapping()
        {
            CreateMap<WorkFlowStepAction, WorkFlowStepActionViewModel>();
        }
    }
}
