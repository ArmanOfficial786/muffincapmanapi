namespace Shared.Application.ViewModel.CommonViewModels;

public record LookupViewModel
{
    public Guid Id { get; init; }
    public string? NameEng { get; init; }
    public string? NameAlt { get; init; }
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public Status Status { get; init; }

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
            CreateMap<OccupationType, LookupViewModel>();
            CreateMap<RelationType, LookupViewModel>();

        }
    }
}
