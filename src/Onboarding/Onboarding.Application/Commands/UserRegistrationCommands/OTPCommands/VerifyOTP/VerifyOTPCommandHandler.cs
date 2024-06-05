namespace Onboarding.Application.Commands.UserRegistrationCommands.OTPCommands.VerifyOTP;
public class VerifyOTPCommandHandler : IRequestHandler<VerifyOTPCommand, Response<UserRegistrationQueryViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public VerifyOTPCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }
    public async Task<Response<UserRegistrationQueryViewModel>> Handle(VerifyOTPCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var otpRepo = _unitOfWork.Repository<OTP>();
            OTP? CheckOtp = otpRepo.GetAll(x => x.Otp == request.otp && x.AttemptCount < 5
                && x.Status == OTPStatus.Issued, null, x => x.UserRegistration).SingleOrDefault();
            if (CheckOtp == null)
            {
                return Response<UserRegistrationQueryViewModel>.FailureResponse(Errors.OTPNotAvailable);
            }
            CheckOtp.AttemptCount++;
            if (CheckOtp.ExpiresOn < DateTime.UtcNow)
            {
                return Response<UserRegistrationQueryViewModel>.FailureResponse(Errors.Custom("OTP has expired. Try again!"));
            }
            CheckOtp.UpdateStatus(OTPStatus.Claimed);
            await _unitOfWork.SaveChangesAsync();
            var userVM = _mapper.Map<UserRegistrationQueryViewModel>(CheckOtp.UserRegistration);
            return Response<UserRegistrationQueryViewModel>.SuccessResponse(userVM, "Verified");
        }
        catch (Exception ex)
        {
            return Response<UserRegistrationQueryViewModel>.FailureResponse(Errors.Exception(ex));
        }


    }
}
