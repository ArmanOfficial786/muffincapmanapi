namespace Common.Application.ViewModels;

public record KYCContactPersonViewModel
{
    public Guid? Id { get; init; }
    public int SeqNo { get; init; }
    public Guid InstitutionDesignation { get; init; }
    public KYCPersonViewModel Person { get; init; }

    public KYCContactPersonViewModel(
        Guid? id,
        int seqNo,
        Guid institutionDesignation,
        KYCPersonViewModel person
    )
    {
        Id = id;
        SeqNo = seqNo;
        InstitutionDesignation = institutionDesignation;
        Person = person;
    }
}
