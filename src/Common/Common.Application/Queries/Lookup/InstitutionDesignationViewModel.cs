using System.Text.Json.Serialization;

namespace Common.Application.Queries.Lookup;
public record InstitutionDesignationViewModel
{

    public Guid Id { get; set; }
    public string? NameEng { get; set; }
    public string? NameAlt { get; set; }
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public Status Status { get; set; }

    public string? Description { get; set; }
    public InstitutionDesignationViewModel(Guid id, string? nameeng, string? namealt, Status status, string? description)
    {
        Id = id;
        NameEng = nameeng;
        NameAlt = namealt;
        Status = status;
        Description = description;
    }

    private class Mapping : Profile
    {
        public Mapping()
        {
            CreateMap<InstitutionDesignation, InstitutionDesignationViewModel>();
        }
    }   
}
