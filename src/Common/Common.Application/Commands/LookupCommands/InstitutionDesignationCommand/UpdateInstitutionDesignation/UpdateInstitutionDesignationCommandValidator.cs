namespace Common.Application.Commands.LookupCommands.InstitutionDesignationCommand.UpdateInstitutionDesignation;
public class UpdateInstitutionDesignationCommandValidator : AbstractValidator<UpdateInstitutionDesignationCommand>
{
    public UpdateInstitutionDesignationCommandValidator()
    {
        _ = RuleFor(x => x.NameEng)
               .NotEmpty()
               .MaximumLength(256);
        _ = RuleFor(x => x.NameAlt)
            .NotEmpty()
            .MaximumLength(256);
        _ = RuleFor(x => x.Description)
            .MaximumLength(1000);
    }
}
