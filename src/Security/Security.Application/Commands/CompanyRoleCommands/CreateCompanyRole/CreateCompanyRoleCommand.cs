namespace Security.Application.Commands.CompanyRoleCommands.CreateCompanyRole;
public class CreateCompanyRoleCommand : IRequest<Response<RoleViewModel>>
{
    public string Name { get; set; }
    public string Desc { get; set; }

    public CreateCompanyRoleCommand(string name, string desc)
    {
        Name = name;
        Desc = desc;
    }
}
