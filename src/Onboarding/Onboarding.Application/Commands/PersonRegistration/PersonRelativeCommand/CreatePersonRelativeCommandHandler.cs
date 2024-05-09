using Onboarding.Application.Commands.PersonRegistration.PersonCommands.CreatePerson;

namespace Onboarding.Application.Commands.PersonRegistration.PersonRelativeCommand;
public class CreatePersonRelativeCommandHandler:IRequestHandler<CreatePersonRelativeCommand, Response<PersonQueryViewModel>>
{

    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public CreatePersonRelativeCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Response<PersonQueryViewModel>> Handle(CreatePersonRelativeCommand request, CancellationToken cancellationToken)
    {
        try
        {
            //var userRepo = _unitOfWork.Repository<UserRegistration>();

            //var userReg = userRepo
            //    .GetAll(x => x.SubmissionNo == request.SubmissionNo, null, x => x.Person)
            //    .FirstOrDefault();
            //if (userReg == null)
            //    return Response<PersonQueryViewModel>.FailureResponse(Errors.NotFound);
            //DirtyPerson? person = new(request.FirstName, request.MiddleName, request.LastName, request.Gender, request.Dob, request.Photo,
            //    request.Boid);
            //userReg.SetPerson(person);
            //await _unitOfWork.SaveChangesAsync();
            //var view = _mapper.Map<PersonQueryViewModel>(person);
          //  return Response<PersonQueryViewModel>.SuccessResponse(view, Messages.SavedSuccessfully);
          await Task.Delay(500);
            return Response<PersonQueryViewModel>.FailureResponse(Errors.NotFound);
        }
        catch (Exception ex)
        {
            return Response<PersonQueryViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
