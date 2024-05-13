namespace Shared.Application.ViewModel.QueryViewModels.PersonViewModels;
public record RelativeQueryViewModel
{
    public Guid Id { get; set; }
    public Guid RelativeId { get; set; }
    public Guid PersonId { get; set; }
    public bool? Nominee { get; set; }

    public Guid RelationTypeId { get; set; }

    public RelativeQueryViewModel(Guid id, Guid relativeId, Guid personId, bool? nominee, Guid relationTypeId)
    {
        Id = id;
        RelativeId = relativeId;
        PersonId = personId;
        Nominee = nominee;
        RelationTypeId = relationTypeId;
    }

    public class Mapping : Profile
    {
        public Mapping()
        {
            CreateMap<DirtyPersonRelative, RelativeQueryViewModel>();
        }
    }
#pragma warning disable CS8618
    public RelativeQueryViewModel() { }
}
