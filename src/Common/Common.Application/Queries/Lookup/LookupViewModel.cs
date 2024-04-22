using AutoMapper;
using Shared.Domain.Entities.LookupEntities;
using Shared.Domain.Enums;

namespace Common.Application.Queries.Lookup;

public record LookupViewModel
{
    public Guid Id { get; set; }
    public string? NameEng { get; set; }
    public string? NameAlt { get; set; }
    public Status Status { get; set; }

    public LookupViewModel(Guid id, string? nameeng, string? namealt, Status status)
    {
        Id = id;
        NameEng = nameeng;
        NameAlt = namealt;
        Status = status;
    }

    private class Mapping : Profile
    {
        public Mapping()
        {
            CreateMap<DocumentType, LookupViewModel>();
        }
    }
}
