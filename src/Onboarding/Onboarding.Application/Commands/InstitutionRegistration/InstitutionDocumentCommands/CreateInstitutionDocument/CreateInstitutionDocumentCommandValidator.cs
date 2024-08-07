namespace Onboarding.Application.Commands.InstitutionRegistration.InstitutionDocumentCommands.CreateInstitutionDocument;
public class CreateInstitutionDocumentCommandValidator : AbstractValidator<CreateInstitutionDocumentCommand>
{
    public CreateInstitutionDocumentCommandValidator()
    {
        _ = RuleFor(x => x.SubmissionNo)
            .NotNull()
            .NotEmpty();
        _ = RuleForEach(x => x.Documents).NotEmpty();
        _ = RuleForEach(x => x.Documents)
            .SetValidator(new DocumentModelValidator());
    }
}

public class DocumentModelValidator : AbstractValidator<InstitutionDocumentModel>
{
    public DocumentModelValidator()
    {
        _ = RuleFor(x => x.DocumentNo)
            .NotNull()
            .MaximumLength(50);
        _ = RuleFor(x => x.IssuedBy)
            .MaximumLength(30);
    }
}
