namespace Common.Application.Commands.LookupCommands.DocumentTypeCommand.CreateDocumentType;
public class CreateDocumentTypeCommandValidator : AbstractValidator<CreateDocumentTypeCommand>
{
    public CreateDocumentTypeCommandValidator()
    {
        RuleFor(x => x.NameEng)
            .NotEmpty()
            .MaximumLength(256);
        RuleFor(x => x.NameAlt)
            .NotEmpty()
            .MaximumLength(256);
    }
}
