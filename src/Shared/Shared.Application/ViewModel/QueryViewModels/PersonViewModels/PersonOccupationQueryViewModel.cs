namespace Shared.Application.ViewModel.QueryViewModels.PersonViewModels;
public class PersonOccupationQueryViewModel
{
    public Guid Id { get; set; }
    public int SeqNo { get; set; }
    public decimal AnnualIncome { get; set; }
    public LookupViewModel OccupationType { get; set; }

    public PersonOccupationQueryViewModel(Guid id, int seqNo, decimal annualIncome, LookupViewModel occupationType)
    {
        Id = id;
        SeqNo = seqNo;
        AnnualIncome = annualIncome;
        OccupationType = occupationType;
    }
    public class Mapping : Profile
    {
        public Mapping()
        {
            CreateMap<DirtyPersonOccupation, PersonOccupationQueryViewModel>();
            CreateMap<PersonOccupation, PersonOccupationQueryViewModel>();
        }
    }
#pragma warning disable CS8618
    public PersonOccupationQueryViewModel() { }
}
