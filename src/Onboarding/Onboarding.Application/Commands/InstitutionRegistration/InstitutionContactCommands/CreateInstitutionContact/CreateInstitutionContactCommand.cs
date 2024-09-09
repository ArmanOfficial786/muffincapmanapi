namespace Onboarding.Application.Commands.InstitutionRegistration.InstitutionContactCommands.CreateInstitutionContact;

public class CreateInstitutionContactCommand : IRequest<Response<InstitutionQueryViewModel>>
{
    public Guid Id { get; set; }
    public List<ContactViewModel> Contacts { get; set; }
    public CreateInstitutionContactCommand(Guid id, List<ContactViewModel> contacts)
    {
        Id = id;
        Contacts = contacts;
    }
}
