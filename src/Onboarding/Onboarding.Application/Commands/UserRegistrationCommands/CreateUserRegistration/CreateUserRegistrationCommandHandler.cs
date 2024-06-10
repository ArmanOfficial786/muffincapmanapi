using Onboarding.Application.Commands.UserRegistrationCommands.OTPCommands.GenerateOTP;

namespace Onboarding.Application.Commands.UserRegistrationCommands.CreateUserRegistration;
public class CreateUserRegistrationCommandHandler : IRequestHandler<CreateUserRegistrationCommand, Response<UserRegistrationQueryViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ITokenClaimsService _tokenClaimsService;
    private readonly ISender _sender;
    public CreateUserRegistrationCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, TokenClaimServiceResolver resolver, ISender sender)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _tokenClaimsService = resolver("onboarding");
        _sender = sender;
    }

    public async Task<Response<UserRegistrationQueryViewModel>> Handle(CreateUserRegistrationCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var userRepo = _unitOfWork.Repository<UserRegistration>();
            var schemeRepo = _unitOfWork.Repository<Scheme>();
            var agentRepo = _unitOfWork.Repository<Agent>();
            Scheme scheme = schemeRepo.GetAll(x => x.Id == request.SchemeId, null, x => x.Company).First();
            if (scheme == null)
            {
                return Response<UserRegistrationQueryViewModel>.FailureResponse(Errors.NotFound);
            }
            Agent? agent = agentRepo.GetAll(x => x.ReferralCode == request.ReferralCode).SingleOrDefault();
            if (agent == null)
            {
                //return Response<UserRegistrationQueryViewModel>.FailureResponse(Errors.NotFound);
            }
            UserRegistration? entity = new(0, request.Boid, request.OtpType ?? 0, request.OtpContact, 0, 0,
                0, scheme, agent);
            userRepo.Insert(entity);
            await _sender.Send(new GenerateOTPCommand(entity.Id, request.OtpType!, request.OtpContact ?? "null"));
            _unitOfWork.SaveChanges();
            await Task.Delay(0, cancellationToken);
            var usersVM = _mapper.Map<UserRegistrationQueryViewModel>(entity);

            // token creation
            User user = new User(scheme.Company, "", "", null, "", "", null, null);
            usersVM.AccessToken = await _tokenClaimsService.GetTokenAsync(user);
            return Response<UserRegistrationQueryViewModel>.SuccessResponse(usersVM, Messages.SavedSuccessfully);

        }
        catch (Exception ex)
        {
            return Response<UserRegistrationQueryViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
