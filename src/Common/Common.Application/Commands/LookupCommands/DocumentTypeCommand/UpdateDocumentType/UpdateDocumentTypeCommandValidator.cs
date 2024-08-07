namespace Common.Application.Commands.LookupCommands.DocumentTypeCommand.UpdateDocumentType;
public class UpdateDocumentTypeCommandValidator : AbstractValidator<UpdateDocumentTypeCommand>
{
    public UpdateDocumentTypeCommandValidator()
    {
        _ = RuleFor(x => x.Id).NotEmpty();
        _ = RuleFor(x => x.NameEng)
            .NotEmpty()
            .MaximumLength(256);
        _ = RuleFor(x => x.NameAlt)
            .NotEmpty()
            .MaximumLength(256);
    }
}
