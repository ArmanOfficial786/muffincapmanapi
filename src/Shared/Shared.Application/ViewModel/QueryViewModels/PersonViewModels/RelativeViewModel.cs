namespace Shared.Application.ViewModel.QueryViewModels.PersonViewModels;
public record RelativeViewModel
{
    public Guid Id { get; init; }
    public Guid RelativeId { get; init; }
    public bool? Nominee { get; init; }

    public Guid RelationTypeId { get; init; }

    public RelativeViewModel(Guid id, Guid relativeId, bool? nominee, Guid relationTypeId)
    {
        Id = id;
        RelativeId = relativeId;
        Nominee = nominee;
        RelationTypeId = relationTypeId;
    }

    public class Mapping : Profile
    {
        public Mapping()
        {
            CreateMap<DirtyPersonRelative, RelativeViewModel>();
        }
    }
}
