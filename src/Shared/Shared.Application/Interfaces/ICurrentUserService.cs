using Security.Domain.Entities;

namespace Shared.Application.Interfaces;

public interface ICurrentUserService
{
    Guid UserId { get; }
    string UserName { get; }
    User UserInfo { get; }
}
