namespace Common.Application.Commands.LookupCommands.OccupationTypeCommand.CreateOccupationType;
public class CreateOccupationTypeCommandValidator : AbstractValidator<CreateOccupationTypeCommand>
{
    public CreateOccupationTypeCommandValidator()
    {
        RuleFor(x => x.NameEng)
            .NotNull()
            .MaximumLength(256);
        RuleFor(x => x.NameAlt)
            .NotNull()
            .MaximumLength(256);
    }
}
