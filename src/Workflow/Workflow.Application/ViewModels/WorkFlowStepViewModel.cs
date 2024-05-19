namespace Workflow.Application.ViewModels;
public class WorkFlowStepViewModel
{
    public int Order { get; private set; }
    public string Name { get; private set; }
    public bool Terminal { get; private set; } 
    public List<WorkFlowStepActionViewModel> Actions = new(); 

    public WorkFlowStepViewModel(int order, string name, bool terminal, List<WorkFlowStepActionViewModel> actions)
    {
        Order = order;
        Name = name;
        Terminal = terminal;
        Actions = actions;
    }
    public class Mapping : Profile
    {
        public Mapping() 
        {
         CreateMap<WorkFlowStep, WorkFlowStepViewModel>();
        }
    }
}
