using AutoMapper;

namespace Security.Application.ViewModels;
public class BranchViewModel
{
    public int Id { get; private set; }
    public string? EngName { get; private set; }
    public string? NepName { get; private set; }
    public string? EngAddress { get; private set; }
    public string? NepAddress { get; private set; }
    public int Agent { get; private set; }
    public Guid? Role { get; private set; }
    public bool IsParent { get; private set; }
    public class Mapping : Profile
    {
        public Mapping()
        {
            CreateMap<Branch, BranchViewModel>()
                .ForMember(x => x.Agent, vm => vm.MapFrom(prop => prop.Agent.Id))
                .ForMember(x => x.Role, vm => vm.MapFrom(MapAgentRole));
        }

        private Guid? MapAgentRole(Branch branch, BranchViewModel vm)
        {
            if (branch.Role != null)
            {
                Guid? Id = branch.Role.Id;
                return Id;
            }
            else
            {
                return null;
            }
        }
    }
}
