using Onboarding.Application.Commands.PersonRegistration.PersonOccupationCommands.DeletePersonOccupation;

namespace Onboarding.Application.Commands.PersonRegistration.PersonRelativeCommand.DeletePersonRelative;
public class DeletePersonRelativeCommandHandler : IRequestHandler<DeletePersonRelativeCommand, Response<string>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public DeletePersonRelativeCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Response<string>> Handle(DeletePersonRelativeCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var relativeRepo = _unitOfWork.Repository<DirtyPersonRelative>();
            var userRepo = _unitOfWork.Repository<UserRegistration>();
#pragma warning disable CS8602
            var userReg = userRepo
               .GetAll(x => x.SubmissionNo == request.SubmissionNo, null, x => x.Person, x => x.Person.Relatives)
               .FirstOrDefault();
            var relativeToDelete = await relativeRepo.GetByIdAsync(request.Id);
            var person = userReg.Person;
            if (relativeToDelete == null)
            {
                return Response<string>.FailureResponse(Errors.NotFound);
            }
             person.RemoveRelative(relativeToDelete);
            await _unitOfWork.SaveChangesAsync();
            return Response<string>.SuccessResponse("Successfully Deleted");

        }
        catch (Exception ex)
        {
            return Response<string>.FailureResponse(Errors.Exception(ex));
        }
    }
}
