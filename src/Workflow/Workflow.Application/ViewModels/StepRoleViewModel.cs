namespace Workflow.Application.ViewModels;
public class StepRoleViewModel
{
    public Guid Id { get; set; }
    public Role Role { get; private set; }

    public StepRoleViewModel(Guid id, Role role)
    {
        Id = id;
        Role = role;
    }
    public class Mapping : Profile
    {
        public Mapping()
        {
            CreateMap<StepRole, StepRoleViewModel>();
        }
    }
}
