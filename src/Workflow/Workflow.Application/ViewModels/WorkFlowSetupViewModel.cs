namespace Workflow.Application.ViewModels;
public class WorkFlowSetupViewModel
{
    public Guid Id { get; set; }
    public Guid ModuleId { get; set; }

    public List<WorkFlowStepViewModel> Steps { get; set; } = [];

    public class Mapping : Profile
    {
        public Mapping()
        {
            _ = CreateMap<WorkFlowSetup, WorkFlowSetupViewModel>();
        }
    }

}
