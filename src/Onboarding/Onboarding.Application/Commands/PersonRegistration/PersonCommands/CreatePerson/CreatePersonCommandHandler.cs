using Onboarding.Domain.Entities;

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
            var personRepo = _unitOfWork.Repository<DirtyPerson>();
            var userRepo = _unitOfWork.Repository<UserRegistration>();

            UserRegistration? userReg = userRepo
                .GetAll(x=>x.SubmissionNo == request.SubmissionNo, null, x => x.Person)
                .FirstOrDefault();
            if (userReg == null)
                return Response<PersonQueryViewModel>.FailureResponse(Errors.NotFound);
            DirtyPerson? person = new(request.FirstName, request.MiddleName, request.LastName, request.Gender, request.Dob, request.Photo,
                request.Boid);
            userReg.SetPerson(person);
            await _unitOfWork.SaveChangesAsync();
            var view = _mapper.Map<PersonQueryViewModel>(person);
            return Response<PersonQueryViewModel>.SuccessResponse(view, Messages.SavedSuccessfully);

        }
        catch (Exception ex)
        {
            return Response<PersonQueryViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
