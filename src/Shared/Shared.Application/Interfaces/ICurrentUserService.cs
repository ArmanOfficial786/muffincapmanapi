using Shared.Domain.DTOs;

namespace Shared.Application.Interfaces;

public interface ICurrentUserService
{
    Guid? UserId { get; }
    string? UserName { get; }
    UserInfo? UserInfo { get; }
    int? CompanyId { get; }
    int? AgentId { get; }
    int? BranchId { get; }
}
