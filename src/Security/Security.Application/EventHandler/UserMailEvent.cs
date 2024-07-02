using Security.Domain.Entities.BaseEntities;

namespace Security.Application.EventHandler;
public class UserMailEvent : BaseEvent
{
    public string? UserName { get; set; }
    public string Email { get; set; }

    public UserMailEvent(string? userName, string email)
    {
        UserName = userName;
        Email = email;
    }
}
