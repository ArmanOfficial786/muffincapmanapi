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

    public AgentViewModel() { }

    public class Mapping : Profile
    {
        public Mapping()
        {
            CreateMap<Agent, AgentViewModel>();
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
            CreateMap<Agent, AgentWithRolesViewModel>();
        }
    }
}
