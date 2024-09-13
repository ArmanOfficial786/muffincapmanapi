namespace Onboarding.Application.Commands.PersonRegistration.PersonRelativeCommand.CreateRelative;
public record CreatePersonRelativeCommand : IRequest<Response<PersonQueryViewModel>>
{
    public Guid Id { get; set; }
    public List<personModel> Relatives { get; set; } = [];
    public CreatePersonRelativeCommand(Guid id, List<personModel> relatives)
    {
        Id = id;
        Relatives = relatives;
    }
}
public class personModel
{
    public PersonViewModel Person { get; set; }
    public Guid RelationTypeId { get; set; }
    public bool? Nominee { get; set; }
    public personModel(PersonViewModel person, Guid relationTypeId, bool? nominee)
    {
        Person = person;
        RelationTypeId = relationTypeId;
        Nominee = nominee;
    }
}
