namespace Onboarding.Application.Commands.PersonRegistration.PersonRelativeCommand.DeletePersonRelative;
public class DeletePersonRelativeCommandHandler : IRequestHandler<DeletePersonRelativeCommand, Response<string>>
{
    private readonly IUnitOfWork _unitOfWork;
    public DeletePersonRelativeCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Response<string>> Handle(DeletePersonRelativeCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var relativeRepo = _unitOfWork.Repository<DirtyPersonRelative>();
            var userRepo = _unitOfWork.Repository<UserRegistration>();
#pragma warning disable CS8602
            var userReg = userRepo
               .GetAll(x => x.Id == request.UserId, null, x => x.Person, x => x.Person.Relatives)
               .FirstOrDefault();
            var relativeToDelete = await relativeRepo.GetByIdAsync(request.Id);
            var person = userReg.Person;
            if (relativeToDelete == null)
            {
                return Response<string>.FailureResponse(Errors.NotFound);
            }
            person.RemoveRelative(relativeToDelete);
            _ = await _unitOfWork.SaveChangesAsync();
            return Response<string>.SuccessResponse("Successfully Deleted");

        }
        catch (Exception ex)
        {
            return Response<string>.FailureResponse(Errors.Exception(ex));
        }
    }
}
