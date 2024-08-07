namespace Common.Application.Commands.LookupCommands.InstitutionDesignationCommand.CreateInstitutionDesignation;
public class CreateInstitutionDesignationCommandValidator : AbstractValidator<CreateInstitutionDesignationCommand>
{
    public CreateInstitutionDesignationCommandValidator()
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
