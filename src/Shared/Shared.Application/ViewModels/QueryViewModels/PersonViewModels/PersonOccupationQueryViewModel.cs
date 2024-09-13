namespace Shared.Application.ViewModels.QueryViewModels.PersonViewModels;
public class PersonOccupationQueryViewModel
{
    public Guid Id { get; set; }
    public int SeqNo { get; set; }
    public decimal AnnualIncome { get; set; }
    public Guid OccupationTypeId { get; set; }

    public PersonOccupationQueryViewModel(Guid id, int seqNo, decimal annualIncome, Guid occupationTypeId)
    {
        Id = id;
        SeqNo = seqNo;
        AnnualIncome = annualIncome;
        OccupationTypeId = occupationTypeId;
    }
    public class Mapping : Profile
    {
        public Mapping()
        {
            _ = CreateMap<DirtyPersonOccupation, PersonOccupationQueryViewModel>()
                .ForMember(x => x.OccupationTypeId, options => options.MapFrom(source => source.Occupation!.Id));

            _ = CreateMap<PersonOccupation, PersonOccupationQueryViewModel>()
                .ForMember(x => x.OccupationTypeId, options => options.MapFrom(source => source.Occupation!.Id));
        }
    }
#pragma warning disable CS8618
    public PersonOccupationQueryViewModel() { }
}
