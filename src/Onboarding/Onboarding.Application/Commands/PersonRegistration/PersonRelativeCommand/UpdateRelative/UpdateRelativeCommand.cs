namespace Onboarding.Application.Commands.PersonRegistration.PersonRelativeCommand.UpdateRelative;
public class UpdateRelativeCommand : IRequest<Response<PersonQueryViewModel>>
{
    public Guid Id { get; set; }
    public List<UpdatepersonModel> Relatives { get; set; } = [];
    public UpdateRelativeCommand(Guid id)
    {
        Id = id;
    }
}
public class UpdatepersonModel
{
    public Guid? Id { get; set; }
    public RelativeCommandViewModel Person { get; set; }
    public Guid RelationTypeId { get; set; }
    public bool? Nominee { get; set; }
    public UpdatepersonModel(Guid? id, RelativeCommandViewModel person, Guid relationTypeId, bool? nominee)
    {
        Id = id;
        Person = person;
        RelationTypeId = relationTypeId;
        Nominee = nominee;
    }
}
