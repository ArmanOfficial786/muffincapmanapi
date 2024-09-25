using AutoMapper;

namespace Security.Application.ViewModels;
public class BranchViewModel
{
    //public Guid Id { get; private set; }
    //public string? EngName { get; private set; }
    //public string? NepName { get; private set; }
    //public string? EngAddress { get; private set; }
    //public string? NepAddress { get; private set; }
    //public Guid AgentId { get; private set; }
    //public Guid? RoleId { get; private set; }
    //public bool IsParent { get; private set; }
    //public class Mapping : Profile
    //{
    //    public Mapping()
    //    {
    //        _ = CreateMap<Branch, BranchViewModel>()
    //            .ForMember(x => x.AgentId, options => options.MapFrom(prop => prop.Agent.Id))
    //            .ForMember(x => x.RoleId, options => options.MapFrom(MapAgentRole));
    //    }

    //    private Guid? MapAgentRole(Branch branch, BranchViewModel vm)
    //    {
    //        if (branch.Role != null)
    //        {
    //            Guid? Id = branch.Role.Id;
    //            return Id;
    //        }
    //        else
    //        {
    //            return null;
    //        }
    //    }
    //}
}

public class BranchListViewModel
{
    //public Guid Id { get; private set; }
    //public string? EngName { get; private set; }
    //public string? NepName { get; private set; }
    //public string? EngAddress { get; private set; }
    //public string? NepAddress { get; private set; }
    //public bool IsParent { get; private set; }

    //public BranchListViewModel() { }

    //public class Mapping : Profile
    //{
    //    public Mapping()
    //    {
    //        _ = CreateMap<Branch, BranchListViewModel>();
    //    }
    //}
}

public class BranchWithRolesViewModel
{
    //public Guid Id { get; private set; }
    //public List<RoleListViewModel> RolesForUser { get; private set; } = [];

    //public BranchWithRolesViewModel() { }

    //public class Mapping : Profile
    //{
    //    public Mapping()
    //    {
    //        _ = CreateMap<Branch, BranchWithRolesViewModel>();
    //    }
    //}
}
