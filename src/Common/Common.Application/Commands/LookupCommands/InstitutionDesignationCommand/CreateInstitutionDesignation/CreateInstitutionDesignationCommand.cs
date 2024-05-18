using Shared.Application.ViewModel.CommonViewModels;

namespace Common.Application.Commands.LookupCommands.InstitutionDesignationCommand.CreateInstitutionDesignation;
public class CreateInstitutionDesignationCommand : IRequest<Response<InstitutionDesignationViewModel>>
{
    public string NameEng { get; private set; }
    public string NameAlt { get; private set; }
    public string Description { get; private set; }

    public CreateInstitutionDesignationCommand(string nameeng, string namealt, string description)
    {
        NameEng = nameeng;
        NameAlt = namealt;
        Description = description;
    }
}
