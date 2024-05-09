namespace Shared.Application.ViewModel.QueryViewModels.PersonViewModels;
public record RelativeViewModel
{
    public Guid Id { get; set; }
    public Guid RelativeId { get; set; }
    public bool? Nominee { get; set; }

    public Guid RelationTypeId { get; set; }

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
