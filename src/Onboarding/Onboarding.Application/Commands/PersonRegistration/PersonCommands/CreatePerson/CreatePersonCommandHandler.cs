namespace Onboarding.Application.Commands.PersonRegistration.PersonCommands.CreatePerson;
public class CreatePersonCommandHandler : IRequestHandler<CreatePersonCommand, Response<PersonQueryViewModel>>
{

    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public CreatePersonCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Response<PersonQueryViewModel>> Handle(CreatePersonCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var userRepo = _unitOfWork.Repository<UserRegistration>();
            var userReg = userRepo
                .GetAll(x => x.SubmissionNo == request.SubmissionNo && x.ToDate == null, null, x => x.Person)
                .FirstOrDefault();
            if (userReg == null)
                return Response<PersonQueryViewModel>.FailureResponse(Errors.NotFound);
            if (userReg.Person != null)
                return Response<PersonQueryViewModel>.FailureResponse(Errors.Custom("Person already exist with given submission no!"));
            DirtyPerson? person = new(request.FirstName, request.MiddleName, request.LastName, request.Gender, request.Dob, request.Photo,
                request.Boid);
            userReg.SetPerson(person);
            _ = await _unitOfWork.SaveChangesAsync();
            var view = _mapper.Map<PersonQueryViewModel>(person);
            return Response<PersonQueryViewModel>.SuccessResponse(view, Messages.SavedSuccessfully);

        }
        catch (Exception ex)
        {
            return Response<PersonQueryViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
