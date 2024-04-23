using AutoMapper;
using Security.Domain.Entities;

namespace Security.Application.ViewModels;
public record AgentVM(int id, string engname, string nepname, string engaddr, string nepaddr, string pan, string regno, bool isparent)
{
    public int Id { get; init; } = id;
    public string EngName { get; init; } = engname;
    public string NepName { get; init; } = nepname;
    public string EngAddress { get; init; } = engaddr;
    public string NepAddress { get; init; } = nepaddr;
    public string Pan { get; init; } = pan;
    public string RegNo { get; init; } = regno;
    public bool IsParent { get; init; } = isparent;

    public class Mapping : Profile
    {
        public Mapping()
        {
            CreateMap<Agent, AgentVM>();
        }
    }

}
