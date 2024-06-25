namespace OpenEnd.Application.Commands.CustomerUserCommands.UpdateCustomerUser;
public record UpdateCustomerUserCommand : IRequest<Response<string>>
{
    public Guid Id { get; init; }
    public string UserName { get; init; }
    public string Password { get; init; }
    public UpdateCustomerUserCommand(Guid id, string username, string password)
    {
        Id = id;
        UserName = username;
        Password = password;
    }
}
