namespace Onboarding.Application.Commands.InstitutionRegistration.InstitutionDocumentCommands.CreateInstitutionDocument;
public class CreateInstitutionDocumentCommandValidator : AbstractValidator<CreateInstitutionDocumentCommand>
{
    public CreateInstitutionDocumentCommandValidator()
    {
        RuleFor(x => x.SubmissionNo)
            .NotNull()
            .NotEmpty();
        RuleForEach(x => x.Documents).NotEmpty();
        RuleForEach(x => x.Documents)
            .SetValidator(new DocumentModelValidator());
    }
}

public class DocumentModelValidator : AbstractValidator<InstitutionDocumentModel>
{
    public DocumentModelValidator()
    {
        RuleFor(x => x.DocumentNo)
            .NotNull()
            .MaximumLength(50);
        RuleFor(x => x.IssuedBy)
            .MaximumLength(30);
    }
}
