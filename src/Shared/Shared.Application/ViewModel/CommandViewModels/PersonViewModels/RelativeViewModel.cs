namespace Shared.Application.ViewModel.CommandViewModels.PersonViewModels;
public record RelativeViewModel
{ 
    public bool? Nominee { get; init; }

    public Guid RelationTypeId { get; init; }

    public RelativeViewModel( bool? nominee, Guid relationTypeId)
    { 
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
