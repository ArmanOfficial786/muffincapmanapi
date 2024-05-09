namespace Shared.Application.ViewModel.CommandViewModels.PersonViewModels;
public record RelativeViewModel
{
    public bool? Nominee { get; set; }

    public Guid RelationTypeId { get; set; }

    public RelativeViewModel(bool? nominee, Guid relationTypeId)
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
