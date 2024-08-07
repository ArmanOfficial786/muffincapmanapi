namespace Common.Application.Commands.LookupCommands.RelationTypeCommand.UpdateRelationType;
internal class UpdateRelationTypeCommandValidator : AbstractValidator<UpdateRelationTypeCommand>
{
    public UpdateRelationTypeCommandValidator()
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
