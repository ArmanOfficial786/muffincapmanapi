namespace Onboarding.Application.Commands.PersonRegistration.PersonRelativeCommand.CreateRelative;
public record CreatePersonRelativeCommand : IRequest<Response<PersonQueryViewModel>>
{
    public long SubmissionNo { get; set; }
    public List<personModel> Persons { get; set; } = new();
    public CreatePersonRelativeCommand(long submissionNo)
    {
        SubmissionNo = submissionNo;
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
