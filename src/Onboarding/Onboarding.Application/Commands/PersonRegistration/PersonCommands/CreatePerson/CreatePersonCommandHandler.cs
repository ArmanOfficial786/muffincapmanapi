namespace Onboarding.Application.Commands.PersonRegistration.PersonCommands.CreatePerson;
public class CreatePersonCommandHandler : IRequestHandler<CreatePersonCommand, Response<PersonViewModel>>
{

    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public CreatePersonCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Response<PersonViewModel>> Handle(CreatePersonCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var userRepo = _unitOfWork.Repository<DirtyPerson>();
            DirtyPerson? entity = new(request.FirstName, request.MiddleName, request.LastName, request.Gender, request.Dob, request.Photo,
                request.Boid);
            await userRepo.InsertAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            var view = _mapper.Map<PersonViewModel>(entity);
            return Response<PersonViewModel>.SuccessResponse(view, Messages.SavedSuccessfully);

        }
        catch (Exception ex)
        {
            return Response<PersonViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
