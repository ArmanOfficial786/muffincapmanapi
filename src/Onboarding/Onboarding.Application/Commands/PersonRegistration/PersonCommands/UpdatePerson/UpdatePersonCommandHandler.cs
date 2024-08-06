namespace Onboarding.Application.Commands.PersonRegistration.PersonCommands.UpdatePerson;
public class UpdatePersonCommandHandler : IRequestHandler<UpdatePersonCommand, Response<PersonQueryViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public UpdatePersonCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Response<PersonQueryViewModel>> Handle(UpdatePersonCommand request, CancellationToken cancellationToken)
    {

        try
        {
            var userRepo = _unitOfWork.Repository<UserRegistration>();

            var userReg = userRepo
                .GetAll(x => x.SubmissionNo == request.SubmissionNo, null, x => x.Person)
                .FirstOrDefault();
            if (userReg == null || userReg.Person == null)
                return Response<PersonQueryViewModel>.FailureResponse(Errors.NotFound);

            var personToUpdate = userReg.Person;
            personToUpdate.UpdatePerson(request.FirstName, request.MiddleName, request.LastName, request.Gender, request.Dob, request.Photo,
                request.Boid);
            _ = await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Response<PersonQueryViewModel>.SuccessResponse(_mapper.Map<PersonQueryViewModel>(personToUpdate), Messages.UpdatedSuccessfully);

        }
        catch (Exception ex)
        {
            return Response<PersonQueryViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
