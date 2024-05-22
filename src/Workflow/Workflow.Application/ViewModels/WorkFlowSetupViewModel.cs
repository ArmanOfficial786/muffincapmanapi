namespace Workflow.Application.ViewModels;
public class WorkFlowSetupViewModel
{
    public Guid Id { get; set; }
    public Guid ModuleId { get; set; }

    public List<WorkFlowStepViewModel> Steps { get; set; } = new List<WorkFlowStepViewModel>();

    public class Mapping : Profile
    {
        public Mapping()
        {
            CreateMap<WorkFlowSetup, WorkFlowSetupViewModel>();
        }
    }

}
