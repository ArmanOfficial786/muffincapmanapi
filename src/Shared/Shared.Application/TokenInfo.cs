using Shared.Domain.DTOs;

namespace Shared.Application;
public class TokenInfo
{
    public Guid? UserId { get; }
    public string? UserName { get; }
    public string? FullName { get; }
    public string? Email { get; }
    public UserInfo? UserInfo { get; }
    public int? CompanyId { get; }
    public string? AgentId { get; }
    public string? BranchId { get; }
    public Guid? CustomerId { get; }
    public string? ProfilePhoto { get; }
    public IList<string> Roles { get; set; }

    public TokenInfo(Guid? userId, string? userName, string? fullName, string? email,
        int? companyId, string? agentId, string? branchId, Guid? customerId, string? profilePhoto,
        IList<string>? roles = null)
    {
        UserId = userId;
        UserName = userName;
        FullName = fullName;
        Email = email;
        CompanyId = companyId;
        AgentId = agentId;
        BranchId = branchId;
        CustomerId = customerId;
        ProfilePhoto = profilePhoto;
        Roles = roles ?? [];
    }
}
