namespace Common.Application.Commands.LookupCommands.OccupationTypeCommand.CreateOccupationType;
public class CreateOccupationTypeCommandValidator : AbstractValidator<CreateOccupationTypeCommand>
{
    public CreateOccupationTypeCommandValidator()
    {
        _ = RuleFor(x => x.NameEng)
            .NotNull()
            .MaximumLength(256);
        _ = RuleFor(x => x.NameAlt)
            .NotNull()
            .MaximumLength(256);
    }
}
