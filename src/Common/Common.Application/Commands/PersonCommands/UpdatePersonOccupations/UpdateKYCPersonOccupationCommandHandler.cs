namespace Common.Application.Commands.PersonCommands.UpdatePersonOccupations;
public class UpdateKYCPersonOccupationCommandHandler : IRequestHandler<UpdateKYCPersonOccupationCommand, Response<PersonQueryViewModel>>
{
    public Task<Response<PersonQueryViewModel>> Handle(UpdateKYCPersonOccupationCommand request, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}
