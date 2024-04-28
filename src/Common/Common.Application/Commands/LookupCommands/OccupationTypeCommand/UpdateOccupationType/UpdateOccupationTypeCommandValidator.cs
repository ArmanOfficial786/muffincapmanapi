namespace Common.Application.Commands.LookupCommands.OccupationTypeCommand.UpdateOccupationType;
internal class UpdateOccupationTypeCommandValidator : AbstractValidator<UpdateOccupationTypeCommand>
{
    public UpdateOccupationTypeCommandValidator()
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

