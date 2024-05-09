namespace Onboarding.Application.Commands.InstitutionRegistration.InstitutionContactCommands.CreateInstitutionContact;

public class CreateInstitutionContactCommand : IRequest<Response<InstitutionQueryViewModel>>
{
    public long SubmissionNo { get; set; }
    public List<ContactViewModel> Contacts { get; set; } 
    public CreateInstitutionContactCommand( long submissionNo, List<ContactViewModel> contacts)
    { 
        SubmissionNo = submissionNo;
        Contacts = contacts;
    }
}
