namespace Onboarding.Application.Commands.UserRegistrationCommands.CreateUserRegistration;
public class CreateUserRegistrationCommandHandler : IRequestHandler<CreateUserRegistrationCommand, Response<UserRegistrationViewModel>>
{

    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ITokenClaimsService _tokenClaimsService;
    public CreateUserRegistrationCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, TokenClaimServiceResolver resolver)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _tokenClaimsService = resolver("onboarding");
    }

    public async Task<Response<UserRegistrationViewModel>> Handle(CreateUserRegistrationCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var userRepo = _unitOfWork.Repository<UserRegistration>();
            UserRegistration? entity = new(0, request.Boid, request.OtpType ?? 0, request.OtpContact, 0, 0, 0);
            userRepo.Insert(entity);
            _unitOfWork.SaveChanges();
            await Task.Delay(0, cancellationToken);
            //var users = await userRepo.GetListAsync<UserRegistrationQueryViewModel>(x => x.ToDate == null);
            UserRegistrationViewModel regVM = _mapper.Map<UserRegistrationViewModel>(entity);
            string token = await _tokenClaimsService.GetTokenAsync(null!);
            regVM.AccessToken = token;
            return Response<UserRegistrationViewModel>.SuccessResponse(regVM, Messages.SavedSuccessfully);

        }
        catch (Exception ex)
        {
            return Response<UserRegistrationViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
