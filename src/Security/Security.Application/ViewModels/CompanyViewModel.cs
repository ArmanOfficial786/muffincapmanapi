using AutoMapper;

namespace Security.Application.ViewModels;
public class CompanyViewModel
{
    public int Id { get; private set; }
    public string? EngName { get; private set; }
    public string? NepName { get; private set; }
    public string? EngAddress { get; private set; }
    public string? NepAddress { get; private set; }
    public string? Phone1 { get; private set; }
    public string? Phone2 { get; private set; }
    public string? Email { get; private set; }
    public string? Pan { get; private set; }
    public string? RegNo { get; private set; }
    public string? Url { get; private set; }

    public CompanyViewModel() { }

    public class Mapping : Profile
    {
        public Mapping()
        {
            _ = CreateMap<Company, CompanyViewModel>();
        }
    }
}

public class CompanyWithRolesViewModel
{
    public int Id { get; private set; }
    public List<RoleListViewModel> RolesForAgent { get; private set; } = [];

    public CompanyWithRolesViewModel() { }

    public class Mapping : Profile
    {
        public Mapping()
        {
            _ = CreateMap<Company, CompanyWithRolesViewModel>();
        }
    }
}
