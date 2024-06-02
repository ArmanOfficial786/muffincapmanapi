namespace Shared.Domain.Entities.LookupEntities;
public class SourceOfFund : BaseEntity
{
    public SourceType SourceType { get; set; }
    [MaxLength(100)]
    public string? Other { get; set; }
    public SourceOfFund(SourceType sourceType, string? other)
    {
        SourceType = sourceType;
        Other = other;
    }
    public SourceOfFund() { }
}
