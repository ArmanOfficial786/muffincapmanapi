namespace Onboarding.Application.Commands.PersonRegistration.PersonCommands.DeletePerson;
public class DeletePersonCommandHandler : IRequestHandler<DeletePersonCommand, Response<string>>
{

    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public DeletePersonCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Response<string>> Handle(DeletePersonCommand request, CancellationToken cancellation)
    {
        try
        {
            var personRepo = _unitOfWork.Repository<DirtyPerson>();
            var personToDelete = await personRepo.GetByIdAsync(request.personId);
            if (personToDelete == null)
            {
                return Response<string>.FailureResponse(Errors.NotFound);
            }
            personRepo.Delete(personToDelete);
            _ = await _unitOfWork.SaveChangesAsync(cancellation);
            return Response<string>.SuccessResponse(Messages.DeletedSuccessfully);
        }
        catch (Exception ex)
        {
            return Response<string>.FailureResponse(Errors.Exception(ex));
        }
    }
}
