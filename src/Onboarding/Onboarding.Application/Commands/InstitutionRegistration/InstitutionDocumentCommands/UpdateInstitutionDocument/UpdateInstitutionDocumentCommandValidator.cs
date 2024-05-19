namespace Onboarding.Application.Commands.InstitutionRegistration.InstitutionDocumentCommands.UpdateInstitutionDocument;
public class UpdateInstitutionDocumentCommandValidator : AbstractValidator<UpdateInstitutionDocumentCommand>
{
    public UpdateInstitutionDocumentCommandValidator()
    {
        RuleFor(x => x.SubmissionNo)
            .NotNull()
            .NotEmpty();
    }
}

public class UpdateDocumentModelValidator : AbstractValidator<UpdateInstitutionDocumentModel>
{
    public UpdateDocumentModelValidator()
    {
        RuleFor(x => x.DocumentNo)
            .NotNull()
            .MaximumLength(50);
        RuleFor(x => x.IssuedBy)
            .MaximumLength(30);
    }
}
