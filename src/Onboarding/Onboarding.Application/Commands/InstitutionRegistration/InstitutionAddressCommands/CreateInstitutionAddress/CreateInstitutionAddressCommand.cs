namespace Onboarding.Application.Commands.InstitutionRegistration.InstitutionAddressCommands.CreateInstitutionAddress;
public class CreateInstitutionAddressCommand : IRequest<Response<InstitutionQueryViewModel>>
{

    public Guid Id { get; set; }
    public List<AddressViewModel> Address { get; set; }


    public CreateInstitutionAddressCommand(Guid id, List<AddressViewModel> address)
    {
        Id = id;
        Address = address;
    }

}
