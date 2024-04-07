using Security.Domain.Entities;
using Shared.Domain.DTOs;

namespace Shared.Application.Interfaces;

public interface ICurrentUserService
{
    Guid UserId { get; }
    string UserName { get; }
    UserInfo UserInfo { get; }
}
