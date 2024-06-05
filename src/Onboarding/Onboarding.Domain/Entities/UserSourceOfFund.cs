namespace Onboarding.Domain.Entities;
public class UserSourceOfFund : BaseEntity
{
    public SourceType SourceType { get; set; }
    [MaxLength(100)]
    public string? Other { get; set; }
    public UserSourceOfFund(SourceType sourceType, string? other)
    {
        SourceType = sourceType;
        Other = other;
    }
    public UserSourceOfFund() { }
}
