namespace Workflow.Application.ViewModels;
public class StepRoleViewModel
{
    public Guid Id { get; set; }
    public string RoleName { get; set; }

    public StepRoleViewModel(Guid id, string roleName)
    {
        Id = id;
        RoleName = roleName;
    }
    public class Mapping : Profile
    {
        public Mapping()
        {
            _ = CreateMap<StepRole, StepRoleViewModel>();
        }
    }
#pragma warning disable CS8618
    private StepRoleViewModel() { }
}
