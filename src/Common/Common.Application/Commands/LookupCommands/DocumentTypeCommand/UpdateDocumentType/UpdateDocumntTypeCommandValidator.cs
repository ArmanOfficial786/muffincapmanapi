namespace Common.Application.Commands.LookupCommands.DocumentTypeCommand.UpdateDocumentType;
public class UpdateDocumntTypeCommandValidator : AbstractValidator<UpdateDocumntTypeCommand>
{
    public UpdateDocumntTypeCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.NameEng)
            .NotEmpty()
            .MaximumLength(256);
        RuleFor(x => x.NameAlt)
            .NotEmpty()
            .MaximumLength(256);
    }
}
