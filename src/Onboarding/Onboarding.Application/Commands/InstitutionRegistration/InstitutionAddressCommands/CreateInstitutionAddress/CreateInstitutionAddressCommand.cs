namespace Onboarding.Application.Commands.InstitutionRegistration.InstitutionAddressCommands.CreateInstitutionAddress;
public class CreateInstitutionAddressCommand : IRequest<Response<InstitutionQueryViewModel>>
{

    public long SubmissionNo { get; set; }
    public List<AddressViewModel> Address { get; set; }


    public CreateInstitutionAddressCommand(long submissionNo, List<AddressViewModel> addresss)
    {
        SubmissionNo = submissionNo;
        Address = addresss;
    }

}
