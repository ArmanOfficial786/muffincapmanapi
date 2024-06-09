using Shared.Domain.Enums;

namespace Common.Application.Queries.Common.ViewModels;
public class DPViewModel
{
    public string? Id { get; set; }
    public string? Name { get; set; }
    public DPViewModel(string id, string name)
    {
        Id = id;
        Name = name;
    }
    public DPViewModel() { }
    private class Mapping : Profile
    {
        public Mapping()
        {
            CreateMap<DP, DPViewModel>();
        }
    }
}
