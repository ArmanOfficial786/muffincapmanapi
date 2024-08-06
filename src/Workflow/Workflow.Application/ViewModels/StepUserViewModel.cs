namespace Workflow.Application.ViewModels;
public class StepUserViewModel
{
    public Guid Id { get; set; }

    public string UserFullName { get; set; }
    public StepUserViewModel(Guid id, string userFullName)
    {
        Id = id;
        UserFullName = userFullName;
    }

    public class Mapping : Profile
    {
        public Mapping()
        {
            _ = CreateMap<StepUser, StepUserViewModel>();
        }
    }
#pragma warning disable CS8618
    public StepUserViewModel() { }
}
