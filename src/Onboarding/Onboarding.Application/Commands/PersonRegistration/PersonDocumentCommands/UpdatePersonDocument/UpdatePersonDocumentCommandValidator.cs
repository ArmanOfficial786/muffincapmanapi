namespace Onboarding.Application.Commands.PersonRegistration.PersonDocumentCommands.UpdatePersonDocument;
public class UpdatenstitutionDocumentCommandValidator : AbstractValidator<UpdatenstitutionDocumentCommand>
{
    public UpdatenstitutionDocumentCommandValidator()
    {
        _ = RuleFor(x => x.SubmissionNo)
            .NotNull()
            .NotEmpty();
        _ = RuleForEach(x => x.Documents).NotEmpty();
        _ = RuleForEach(x => x.Documents).SetValidator(new UpdateDocumentModelValidator());
    }
}

public class UpdateDocumentModelValidator : AbstractValidator<UpdatePersonDocumentModel>
{
    public UpdateDocumentModelValidator()
    {
        _ = RuleFor(x => x.DocumentNo)
            .NotNull()
            .MaximumLength(50);
        _ = RuleFor(x => x.IssuedBy)
            .MaximumLength(30);
    }
}
