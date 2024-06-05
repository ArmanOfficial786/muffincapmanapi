namespace Onboarding.Application.Commands.PersonRegistration.PersonDocumentCommands.CreatePersonDocument;
public class CreatePersonDocumentCommandValidator : AbstractValidator<CreatePersonDocumentCommand>
{
    public CreatePersonDocumentCommandValidator()
    {
        RuleFor(x => x.SubmissionNo)
            .NotNull()
            .NotEmpty();
        RuleForEach(x => x.Documents).NotEmpty();
        RuleForEach(x => x.Documents).SetValidator(new DocumentModelValidator());
    }
}

public class DocumentModelValidator : AbstractValidator<PersonDocumentModel>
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
