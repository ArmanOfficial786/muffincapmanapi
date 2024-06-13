using Security.Domain.Enums;

namespace Workflow.Application.ViewModels;
public class WorkFlowStepViewModel
{
    public Guid Id { get; set; }
    public int Order { get; private set; }
    public string Name { get; private set; }
    public bool Initial { get; private set; }
    public bool Terminal { get; private set; }
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public VerificationStatus VerificationStatus { get; private set; }
    public List<WorkFlowStepActionViewModel> Actions { get; set; } = new List<WorkFlowStepActionViewModel>();
    public List<StepUserViewModel> Users { get; set; } = new List<StepUserViewModel>();
    public List<StepRoleViewModel> Roles { get; set; } = new List<StepRoleViewModel>();

    public WorkFlowStepViewModel(Guid id, int order, string name, bool terminal, VerificationStatus verificationStatus)
    {
        Id = id;
        Order = order;
        Name = name;
        Terminal = terminal;
        VerificationStatus = verificationStatus;
    }
    public class Mapping : Profile
    {
        public Mapping()
        {
            CreateMap<WorkFlowStep, WorkFlowStepViewModel>()
                .ForMember(x => x.Roles, options => options.MapFrom(prop => prop.Roles.Where(x => x.ToDate == null)))
                .ForMember(x => x.Users, options => options.MapFrom(prop => prop.Users.Where(x => x.ToDate == null)));
        }
    }
}
