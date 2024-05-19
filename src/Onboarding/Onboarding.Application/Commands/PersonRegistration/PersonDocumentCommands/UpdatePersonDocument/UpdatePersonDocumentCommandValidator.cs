namespace Onboarding.Application.Commands.PersonRegistration.PersonDocumentCommands.UpdatePersonDocument;
public class UpdatenstitutionDocumentCommandValidator : AbstractValidator<UpdatenstitutionDocumentCommand>
{
    public UpdatenstitutionDocumentCommandValidator()
    {
        RuleFor(x => x.SubmissionNo)
            .NotNull()
            .NotEmpty();
    }
}

public class UpdateDocumentModelValidator : AbstractValidator<UpdatePersonDocumentModel>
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
