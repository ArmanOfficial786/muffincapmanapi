namespace Common.Application.Commands.LookupCommands.RelationTypeCommand.UpdateRelationType;
internal class UpdateRelationTypeCommandValidator : AbstractValidator<UpdateRelationTypeCommand>
{
    public UpdateRelationTypeCommandValidator()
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
