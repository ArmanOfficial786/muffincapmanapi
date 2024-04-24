using AutoMapper;
using Security.Domain.Entities;

namespace Security.Application.ViewModels;
public record AgentViewModel
{
    public int Id { get; init; }
    public string EngName { get; init; }
    public string NepName { get; init; }
    public string EngAddress { get; init; }
    public string NepAddress { get; init; }
    public string Pan { get; init; }
    public string RegNo { get; init; }
    public bool IsParent { get; init; }

    public AgentViewModel(
        int id,
        string engname,
        string nepname,
        string engaddress,
        string nepaddress,
        string pan,
        string regno,
        bool isparent
    )
    {
        Id = id;
        EngName = engname;
        NepName = nepname;
        EngAddress = engaddress;
        NepAddress = nepaddress;
        Pan = pan;
        RegNo = regno;
        IsParent = isparent;
    }

    public class Mapping : Profile
    {
        public Mapping()
        {
            CreateMap<Agent, AgentViewModel>();
        }
    }
}
