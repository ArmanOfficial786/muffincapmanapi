using Shared.Application.ViewModel.CommonViewModels;

namespace Common.Application.Commands.LookupCommands.InstitutionDesignationCommand.UpdateInstitutionDesignation;
public class UpdateInstitutionDesignationCommand : IRequest<Response<InstitutionDesignationViewModel>>
{
    public Guid Id { get; init; }
    public string NameEng { get; init; }
    public string NameAlt { get; init; }
    public string Description { get; init; }

    public UpdateInstitutionDesignationCommand(Guid id, string nameeng, string namealt, string description)
    {
        Id = id;
        NameEng = nameeng;
        NameAlt = namealt;
        Description = description;
    }
}
