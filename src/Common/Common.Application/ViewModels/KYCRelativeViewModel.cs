namespace Common.Application.ViewModels;

public record KYCRelativeViewModel
{
    public Guid? Id { get; init; }
    public bool Nominee { get; init; }
    public Guid RelationTypeId { get; init; }
    public KYCPersonViewModel Relative { get; init; }

    public KYCRelativeViewModel(
        Guid? id,
        bool nominee,
        Guid relationTypeId,
        KYCPersonViewModel relative
    )
    {
        Id = id;
        Nominee = nominee;
        RelationTypeId = relationTypeId;
        Relative = relative;
    }
}
