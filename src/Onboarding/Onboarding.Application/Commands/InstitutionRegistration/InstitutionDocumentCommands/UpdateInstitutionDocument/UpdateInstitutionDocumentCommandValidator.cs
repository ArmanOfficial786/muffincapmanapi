namespace Onboarding.Application.Commands.InstitutionRegistration.InstitutionDocumentCommands.UpdateInstitutionDocument;
public class UpdateInstitutionDocumentCommandValidator : AbstractValidator<UpdateInstitutionDocumentCommand>
{
    public UpdateInstitutionDocumentCommandValidator()
    {
        _ = RuleFor(x => x.SubmissionNo)
            .NotNull()
            .NotEmpty();
        _ = RuleForEach(x => x.Documents).NotEmpty();
        _ = RuleForEach(x => x.Documents)
           .SetValidator(new UpdateDocumentModelValidator());
    }
}

public class UpdateDocumentModelValidator : AbstractValidator<UpdateInstitutionDocumentModel>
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
