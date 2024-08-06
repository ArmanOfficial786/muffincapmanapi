namespace Common.Application.Commands.LookupCommands.OccupationTypeCommand.UpdateOccupationType;
internal class UpdateOccupationTypeCommandValidator : AbstractValidator<UpdateOccupationTypeCommand>
{
    public UpdateOccupationTypeCommandValidator()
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

