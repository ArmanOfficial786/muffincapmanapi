using Shared.Application.ViewModel.CommandViewModels.PersonViewModels;

namespace Onboarding.Application.Commands.PersonRegistration.PersonRelativeCommand;
public record CreatePersonRelativeCommand:IRequest<Response<PersonQueryViewModel>>
{
    public bool? Nominee { get; set; }

    public Guid RelationTypeId { get; set; }
    public PersonViewModel Person { get; set; }
    public CreatePersonRelativeCommand(bool? nominee, Guid relationTypeId,PersonViewModel person)
    {
        Nominee = nominee;
        RelationTypeId = relationTypeId;
        Person = person;

    }
}
