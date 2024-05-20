namespace Workflow.Application.ViewModels;
public class WorkFlowStepViewModel
{
    public int Order { get; private set; }
    public string Name { get; private set; }
    public bool Terminal { get; private set; }
    public List<WorkFlowStepActionViewModel> Actions = new List<WorkFlowStepActionViewModel>();
    public List<StepUserViewModel> Users = new List<StepUserViewModel>();
    public List<StepRoleViewModel> Roles = new List<StepRoleViewModel>();

    public WorkFlowStepViewModel(int order, string name, bool terminal)
    {
        Order = order;
        Name = name;
        Terminal = terminal;
    }
    public class Mapping : Profile
    {
        public Mapping()
        {
            CreateMap<WorkFlowStep, WorkFlowStepViewModel>();
        }
    }
}
