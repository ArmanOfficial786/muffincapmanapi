namespace Workflow.Application.ViewModels;
public class StepUserViewModel
{
    public Guid Id { get; set; }
    public User User { get; private set; }
    public StepUserViewModel(Guid id, User user)
    {
        Id = id;
        User = user;
    }

    public class Mapping : Profile
    {
        public Mapping()
        {
            CreateMap<StepUser, StepUserViewModel>();
        }
    }
}
