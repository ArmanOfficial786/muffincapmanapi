namespace Security.Application.Commands.CompanyCommands.CreateCompany;
public record CreateCompanyCommand(
    string EngName,
    string NepName,
    string EngAddress,
    string NepAddress,
    string Phone1,
    string Phone2,
    string Email,
    string Pan,
    string RegNo,
    string Url,
    string MainUserUsername,
    string MainUserEmail,
    string MainUserContact
) : IRequest<Response<CompanyViewModel>>;
