namespace Onboarding.Application.Commands.UserRegistrationCommands.CreateUserRegistration;
public class CreateUserRegistrationCommandHandler : IRequestHandler<CreateUserRegistrationCommand, Response<List<UserRegistrationQueryViewModel>>>
{

    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public CreateUserRegistrationCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Response<List<UserRegistrationQueryViewModel>>> Handle(CreateUserRegistrationCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var userRepo = _unitOfWork.Repository<UserRegistration>();
            UserRegistration? entity = new(0, request.Boid, request.OtpType ?? 0, request.OtpContact, 0, 0, 0);
            userRepo.Insert(entity);
            _unitOfWork.SaveChanges();
            await Task.Delay(0, cancellationToken);
            var users = await userRepo.GetListAsync<UserRegistrationQueryViewModel>(x => x.ToDate == null);
            return Response<List<UserRegistrationQueryViewModel>>.SuccessResponse(users, Messages.SavedSuccessfully);

        }
        catch (Exception ex)
        {
            return Response<List<UserRegistrationQueryViewModel>>.FailureResponse(Errors.Exception(ex));
        }
    }
}
