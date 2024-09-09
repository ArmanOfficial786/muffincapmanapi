namespace Onboarding.Application.Commands.PersonRegistration.PersonDocumentCommands.CreatePersonDocument;
public class CreatePersonDocumentCommandValidator : AbstractValidator<CreatePersonDocumentCommand>
{
    public CreatePersonDocumentCommandValidator()
    {
        _ = RuleForEach(x => x.Documents).NotEmpty();
        _ = RuleForEach(x => x.Documents).SetValidator(new DocumentModelValidator());
    }
}

public class DocumentModelValidator : AbstractValidator<PersonDocumentModel>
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
