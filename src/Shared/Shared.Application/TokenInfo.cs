using Shared.Domain.DTOs;

namespace Shared.Application;
public class TokenInfo
{
    public Guid? UserId { get; }
    public string? UserName { get; }
    public UserInfo? UserInfo { get; }
    public int? CompanyId { get; }
    public Guid? AgentId { get; } 
    public Guid? BranchId { get; }
    public Guid? CustomerId { get; }
    
}
