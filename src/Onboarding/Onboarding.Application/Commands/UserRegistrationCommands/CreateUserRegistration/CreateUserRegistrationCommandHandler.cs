using Shared.Application;

namespace Onboarding.Application.Commands.UserRegistrationCommands.CreateUserRegistration;

public class CreateUserRegistrationCommandHandler
    : IRequestHandler<CreateUserRegistrationCommand, Response<UserRegistrationQueryViewModel>>
{
    private readonly RandomNumberGenerator rng = RandomNumberGenerator.Create();
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUserService;
    private readonly ITokenClaimsService _tokenClaimsService;
    private readonly AppConfig _appConfig;
    private readonly IHashService _hashService;

    public CreateUserRegistrationCommandHandler(
        IUnitOfWork unitOfWork,
        IMapper mapper,
        ICurrentUserService currentUserService,
        ITokenClaimsService tokenClaimsService,
        IOptions<AppConfig> appOptions,
        IHashService hashService
    )
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _currentUserService = currentUserService;
        _tokenClaimsService = tokenClaimsService;
        _appConfig = appOptions.Value;
        _hashService = hashService;
    }

    public async Task<Response<UserRegistrationQueryViewModel>> Handle(
        CreateUserRegistrationCommand request,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var userRepo = _unitOfWork.Repository<UserRegistration>();
            var agentRepo = _unitOfWork.Repository<Agent>();
            var companyRepo = _unitOfWork.Repository<Company>();
            var customerUserRepo = _unitOfWork.Repository<CustomerUser>();

            CustomerUser? existingCustomer = await customerUserRepo.GetSingleOrDefaultAsync(
                x => x.UserName == request.Boid,
                true,
                cancellationToken
            );
            if (existingCustomer != null)
            {
                return Response<UserRegistrationQueryViewModel>.FailureResponse(
                    Errors.BOIDAlreadyExists
                );
            }
            var bytes = new byte[4];
            rng.GetBytes(bytes);
            string generatedOTP = BitConverter.ToUInt32(bytes, 0).ToString().Substring(0, 6);
            string hashedOTP = _hashService.GetSHA256Hash(generatedOTP);

            Agent? agent = agentRepo
                .GetAll(x => x.ReferralCode == request.ReferralCode)
                .SingleOrDefault();
            var id = _currentUserService.AgentId;
            if (agent == null && id == null)
            {
                //return Response<UserRegistrationQueryViewModel>.FailureResponse(Errors.NotFound);
            }
            var company = (
                await companyRepo.GetSingleOrDefaultAsync(
                    x => x.Id == request.CompanyId,
                    false,
                    cancellationToken
                )
            )!;

            var agentByCurrentService = (
                await agentRepo.GetSingleOrDefaultAsync(x => x.Id == id, false, cancellationToken)
            )!;

            var existingUser = userRepo
                .GetAll(
                    x =>
                        x.Boid == request.Boid
                        && x.OtpType == request.OtpType
                        && x.OtpContact == request.OtpContact,
                    null,
                    x => x.Otps,
                    x => x.Person,
                    x => x.Institution
                )
                .SingleOrDefault();
            if (existingUser != null)
            {
                var existingUserOTP = existingUser.Otps.SingleOrDefault(x =>
                    x.AttemptCount < 5 && x.Status == OTPStatus.Issued
                );
                if (existingUserOTP != null)
                {
                    existingUserOTP.UpdateStatus(OTPStatus.Invalid);
                }
                OTP? otpEntity =
                    new(
                        hashedOTP,
                        existingUser,
                        DateTime
                            .UtcNow.AddDays(_appConfig.OTPLifeTime.Day)
                            .AddHours(_appConfig.OTPLifeTime.Hour)
                            .AddMinutes(_appConfig.OTPLifeTime.Minute)
                    );
                var evnt = new SendOtpEvent(generatedOTP, request.OtpType, request.OtpContact);
                existingUser.AddDomainEvent(evnt);
                existingUser.SaveOTP(otpEntity);
                _ = _unitOfWork.SaveChanges();
                var usersVM = _mapper.Map<UserRegistrationQueryViewModel>(existingUser);
                // token creation
                TokenInfo tokenInfo =
                    new(
                        null,
                        existingUser.Boid,
                        null,
                        existingUser.OtpType == OtpType.Email ? existingUser.OtpContact : null,
                        company.Id,
                        null,
                        null,
                        null,
                        null
                    );
                usersVM.AccessToken = _tokenClaimsService.GetToken(tokenInfo);
                return Response<UserRegistrationQueryViewModel>.SuccessResponse(
                    usersVM,
                    "OTP has been sent!"
                );
            }
            else
            {
                UserRegistration? entity =
                    new(
                        request.Boid,
                        request.OtpType ?? 0,
                        request.OtpContact,
                        0,
                        Status.Active,
                        agent ?? agentByCurrentService,
                        company
                    );
                userRepo.Insert(entity);
                OTP? otpEntity =
                    new(
                        hashedOTP,
                        entity,
                        DateTime
                            .UtcNow.AddDays(_appConfig.OTPLifeTime.Day)
                            .AddHours(_appConfig.OTPLifeTime.Hour)
                            .AddMinutes(_appConfig.OTPLifeTime.Minute)
                    );
                entity.SaveOTP(otpEntity);
                var evnt = new SendOtpEvent(generatedOTP, request.OtpType, request.OtpContact);
                entity.AddDomainEvent(evnt);
                _ = _unitOfWork.SaveChanges();
                var usersVM = _mapper.Map<UserRegistrationQueryViewModel>(entity);
                // token creation
                TokenInfo tokenInfo =
                    new(
                        null,
                        entity.Boid,
                        null,
                        entity.OtpType == OtpType.Email ? entity.OtpContact : null,
                        company.Id,
                        null,
                        null,
                        null,
                        null
                    );
                usersVM.AccessToken = _tokenClaimsService.GetToken(tokenInfo);
                return Response<UserRegistrationQueryViewModel>.SuccessResponse(
                    usersVM,
                    Messages.SavedSuccessfully
                );
            }
        }
        catch (Exception ex)
        {
            return Response<UserRegistrationQueryViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
