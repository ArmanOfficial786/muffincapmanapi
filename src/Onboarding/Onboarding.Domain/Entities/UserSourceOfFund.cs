namespace Onboarding.Domain.Entities;
public class UserSourceOfFund : BaseEntity
{
    public SourceType SourceType { get; set; }
    public string? Names { get; set; }
    public UserSourceOfFund(SourceType sourceType, string? names)
    {
        SourceType = sourceType;
        Names = names;
    }
    public UserSourceOfFund() { }
}
