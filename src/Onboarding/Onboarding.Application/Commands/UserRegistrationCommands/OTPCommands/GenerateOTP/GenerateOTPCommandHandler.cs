namespace Onboarding.Application.Commands.UserRegistrationCommands.OTPCommands.GenerateOTP;

public class GenerateOTPCommandHandler : IRequestHandler<GenerateOTPCommand, Response<string>>
{
    private readonly RandomNumberGenerator rng = RandomNumberGenerator.Create();
    private readonly IUnitOfWork _unitOfWork;
    private readonly AppConfig _appConfig;
    private readonly IHashService _hashService;

    public GenerateOTPCommandHandler(
        IUnitOfWork unitOfWork,
        IOptions<AppConfig> appOptions,
        IHashService hashService
    )
    {
        _unitOfWork = unitOfWork;
        _appConfig = appOptions.Value;
        _hashService = hashService;
    }

    public async Task<Response<string>> Handle(
        GenerateOTPCommand request,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var otpRepo = _unitOfWork.Repository<OTP>();
            var userRepo = _unitOfWork.Repository<UserRegistration>();
            var user = userRepo.GetById(request.UserId);
            var existingUserOTP = await otpRepo.GetSingleOrDefaultAsync(
                x =>
                    x.UserRegistration == user
                    && x.AttemptCount < 5
                    && x.Status == OTPStatus.Issued,
                false,
                cancellationToken
            );
            if (existingUserOTP != null)
            {
                existingUserOTP.UpdateStatus(OTPStatus.Invalid);
            }
            var bytes = new byte[4];
            rng.GetBytes(bytes);
            var generatedOTP = BitConverter.ToUInt16(bytes, 0).ToString().Substring(0, 6);
            string hashedOTP = _hashService.GetSHA256Hash(generatedOTP);
            if (user == null)
            {
                return Response<string>.FailureResponse(Errors.NotFound);
            }
            OTP? entity =
                new(
                    hashedOTP,
                    user,
                    DateTime
                        .UtcNow.AddDays(_appConfig.OTPLifeTime.Day)
                        .AddHours(_appConfig.OTPLifeTime.Hour)
                        .AddMinutes(_appConfig.OTPLifeTime.Minute)
                );
            otpRepo.Insert(entity);
            _ = await _unitOfWork.SaveChangesAsync();
            return Response<string>.SuccessResponse(generatedOTP);
        }
        catch (Exception ex)
        {
            return Response<string>.FailureResponse(Errors.Exception(ex));
        }
    }
}
