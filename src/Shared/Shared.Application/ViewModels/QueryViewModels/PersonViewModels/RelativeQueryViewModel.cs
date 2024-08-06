namespace Shared.Application.ViewModels.QueryViewModels.PersonViewModels;
public record RelativeQueryViewModel
{
    public Guid Id { get; set; }
    public Guid RelativeId { get; set; }
    public bool? Nominee { get; set; }
    public Guid RelationTypeId { get; set; }
    public RelativePersonQueryViewModel Relative { get; set; }

    public RelativeQueryViewModel(Guid id, Guid relativeId, bool? nominee, Guid relationTypeId, RelativePersonQueryViewModel relative)
    {
        Id = id;
        RelativeId = relativeId;
        Nominee = nominee;
        RelationTypeId = relationTypeId;
        Relative = relative;
    }

    public class Mapping : Profile
    {
        public Mapping()
        {
            _ = CreateMap<DirtyPersonRelative, RelativeQueryViewModel>();
            _ = CreateMap<PersonRelative, RelativeQueryViewModel>();
        }
    }
#pragma warning disable CS8618
    public RelativeQueryViewModel() { }
}
