namespace Shared.Domain.Entities.LookupEntities;
public class SourceOfFund : BaseEntity
{
    public SourceType SourceType { get; set; }
    public string? Names { get; set; }
    public SourceOfFund(SourceType sourceType, string? names)
    {
        SourceType = sourceType;
        Names = names;
    }
    public SourceOfFund() { }
}
