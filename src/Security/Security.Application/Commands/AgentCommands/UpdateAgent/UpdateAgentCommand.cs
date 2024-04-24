using Security.Application.ViewModels;
using Shared.Domain.DTOs;

namespace Security.Application.Commands.AgentCommands.UpdateAgent;
public class UpdateAgentCommand : IRequest<Response<AgentViewModel>>
{
    public int Id { get; private set; }
    public string EngName { get; private set; }
    public string NepName { get; private set; }
    public string EngAddress { get; private set; }
    public string NepAddress { get; private set; }
    public string Pan { get; private set; }
    public string RegNo { get; private set; }
    public bool IsParent { get; private set; }

    public UpdateAgentCommand(
        int id, 
        string engname, 
        string nepname, 
        string engaddress, 
        string nepaddress, 
        string pan, 
        string regno, 
        bool isparent
    )
    {
        Id = id;
        EngName = engname;
        NepName = nepname;
        EngAddress = engaddress;
        NepAddress = nepaddress;
        Pan = pan;
        RegNo = regno;
        IsParent = isparent;
    }
}
