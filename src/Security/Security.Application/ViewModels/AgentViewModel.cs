using AutoMapper;

namespace Security.Application.ViewModels;
public class AgentViewModel
{
    public Guid Id { get; private set; }
    public string? EngName { get; private set; }
    public string? NepName { get; private set; }
    public string? EngAddress { get; private set; }
    public string? NepAddress { get; private set; }
    public string? Pan { get; private set; }
    public string? RegNo { get; private set; }
    public bool IsParent { get; private set; }
    public Guid? RoleId { get; private set; }
    public string? RoleName { get; private set; }
    public string? ReferralCode { get; private set; }

    public AgentViewModel() { }

    public class Mapping : Profile
    {
        public Mapping()
        {
            _ = CreateMap<Agent, AgentViewModel>()
                .ForMember(x => x.RoleId, options => options.MapFrom(MapRoleId))
                .ForMember(x => x.RoleName, options => options.MapFrom(prop => prop.Role!.Role.Name));
        }

        private Guid? MapRoleId(Agent agent, AgentViewModel vm)
        {
            if (agent.Role == null)
            {
                return null;
            }
            return agent.Role.Id;
        }
    }
}

public class AgentWithRolesViewModel
{
    public Guid Id { get; private set; }
    public List<RoleListViewModel> RolesForBranch { get; private set; } = [];

    public AgentWithRolesViewModel() { }

    public class Mapping : Profile
    {
        public Mapping()
        {
            _ = CreateMap<Agent, AgentWithRolesViewModel>();
        }
    }
}
