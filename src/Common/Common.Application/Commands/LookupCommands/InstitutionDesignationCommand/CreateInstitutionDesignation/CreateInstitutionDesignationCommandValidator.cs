namespace Common.Application.Commands.LookupCommands.InstitutionDesignationCommand.CreateInstitutionDesignation;
public class CreateInstitutionDesignationCommandValidator : AbstractValidator<CreateInstitutionDesignationCommand>
{
    public CreateInstitutionDesignationCommandValidator()
    {
        RuleFor(x => x.NameEng)
               .NotEmpty()
               .MaximumLength(256);
        RuleFor(x => x.NameAlt)
            .NotEmpty()
            .MaximumLength(256);
        RuleFor(x => x.Description)
            .MaximumLength(1000);
    }
}
